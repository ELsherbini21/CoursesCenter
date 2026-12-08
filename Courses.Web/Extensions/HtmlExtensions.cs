using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Courses.Web.Extensions;

public static class HtmlExtensions
{
    /// <summary>The user's picture, or a circle with their initials when there is none.</summary>
    public static IHtmlContent Avatar(this IHtmlHelper html, string name, string? pictureUrl, string cssClass = "")
    {
        var tag = new TagBuilder(string.IsNullOrEmpty(pictureUrl) ? "span" : "img");
        tag.AddCssClass($"avatar {cssClass}".Trim());

        if (string.IsNullOrEmpty(pictureUrl))
        {
            var initials = string.Concat(name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(p => p[0]));
            tag.InnerHtml.Append(initials.ToUpperInvariant());
        }
        else
        {
            tag.TagRenderMode = TagRenderMode.SelfClosing;
            tag.Attributes["src"] = pictureUrl;
            tag.Attributes["alt"] = name;
        }

        return tag;
    }
}
