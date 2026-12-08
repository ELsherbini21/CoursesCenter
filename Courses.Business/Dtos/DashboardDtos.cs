namespace Courses.Business.Dtos;

public record Stat(string Label, string Value, string Icon);

public record Chart(string Title, string Type, List<string> Labels, List<int> Values);

public record Dashboard(List<Stat> Stats, List<Chart> Charts, List<AttemptItem> RecentAttempts);
