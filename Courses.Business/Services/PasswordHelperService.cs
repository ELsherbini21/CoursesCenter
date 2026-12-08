using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Courses.Business.Services;

public record PasswordAdvice(int Score, string Label, string Feedback, bool FromAi);

public interface IPasswordHelperService
{
    Task<PasswordAdvice> AnalyzeAsync(string password);
    string Generate();
}

/// <summary>
/// Password strength and password generation, with optional advice from Google Gemini.
/// The password itself is NEVER sent to Gemini: only facts about it (length, kinds of characters).
/// The API key stays on the server (user-secrets), so the browser never sees it.
/// </summary>
public class PasswordHelperService(HttpClient http, IConfiguration configuration, ILogger<PasswordHelperService> logger)
    : IPasswordHelperService
{
    private static readonly string[] Labels = ["Very weak", "Weak", "Fair", "Good", "Strong"];
    private static readonly string[] CommonParts = ["password", "pass", "123456", "qwerty", "admin", "welcome"];

    public string Generate()
    {
        const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        const string lower = "abcdefghijkmnpqrstuvwxyz";
        const string digits = "23456789";
        const string symbols = "!@#$%&*?";
        const int length = 14;

        // At least one of each kind, then fill the rest and shuffle.
        var chars = new List<char>
        {
            RandomFrom(upper), RandomFrom(lower), RandomFrom(digits), RandomFrom(symbols)
        };
        while (chars.Count < length)
            chars.Add(RandomFrom(upper + lower + digits + symbols));

        var shuffled = chars.ToArray();
        RandomNumberGenerator.Shuffle(shuffled.AsSpan());
        return new string(shuffled);

        static char RandomFrom(string set) => set[RandomNumberGenerator.GetInt32(set.Length)];
    }

    public async Task<PasswordAdvice> AnalyzeAsync(string password)
    {
        var hasUpper = password.Any(char.IsUpper);
        var hasLower = password.Any(char.IsLower);
        var hasDigit = password.Any(char.IsDigit);
        var hasSymbol = password.Any(c => !char.IsLetterOrDigit(c));
        var isCommon = CommonParts.Any(p => password.Contains(p, StringComparison.OrdinalIgnoreCase));

        var score = new[] { password.Length >= 8, password.Length >= 12, hasUpper && hasLower, hasDigit && hasSymbol }
            .Count(passed => passed);
        if (isCommon) score = Math.Min(score, 1);

        var tips = new List<string>();
        if (password.Length < 12) tips.Add("use 12 or more characters");
        if (!hasUpper || !hasLower) tips.Add("mix capital and small letters");
        if (!hasDigit) tips.Add("add a number");
        if (!hasSymbol) tips.Add("add a symbol");
        if (isCommon) tips.Add("avoid common words");
        var localFeedback = tips.Count == 0 ? "Nice, this is a strong password." : $"Tip: {string.Join(", ", tips)}.";

        var traits = $"length {password.Length}; capital letters: {hasUpper}; small letters: {hasLower}; " +
                     $"numbers: {hasDigit}; symbols: {hasSymbol}; contains a common word: {isCommon}";
        var aiFeedback = await AskGeminiAsync(
            "You are a friendly security coach. A user's password has these properties: " + traits +
            ". In at most two short sentences, say how strong it is and how to improve it.");

        return new PasswordAdvice(score, Labels[score], aiFeedback ?? localFeedback, aiFeedback is not null);
    }

    private async Task<string?> AskGeminiAsync(string prompt)
    {
        var apiKey = configuration["Gemini:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey)) return null;

        var model = configuration["Gemini:Model"] ?? "gemini-2.5-flash";
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, $"v1beta/models/{model}:generateContent");
            request.Headers.Add("x-goog-api-key", apiKey);
            request.Content = JsonContent.Create(new { contents = new[] { new { parts = new[] { new { text = prompt } } } } });

            using var response = await http.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Gemini returned status {Status}", response.StatusCode);
                return null;
            }

            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            return json.RootElement.GetProperty("candidates")[0]
                .GetProperty("content").GetProperty("parts")[0]
                .GetProperty("text").GetString()?.Trim();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException
                                       or KeyNotFoundException or InvalidOperationException or IndexOutOfRangeException)
        {
            logger.LogWarning(ex, "Gemini advice is not available");
            return null;
        }
    }
}
