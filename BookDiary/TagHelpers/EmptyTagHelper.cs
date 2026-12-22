using Microsoft.AspNetCore.Razor.TagHelpers;

namespace BookDiary.TagHelpers
{
    /// <summary>
    /// Estado vacío con guía. <br-empty icon="users" title="Aún no sigues a nadie">Texto <a …>acción</a></br-empty>
    /// </summary>
    [HtmlTargetElement("br-empty")]
    public class EmptyTagHelper : TagHelper
    {
        /// <summary>Nombre del icono del sprite sin el prefijo "i-" (por defecto "inbox").</summary>
        public string Icon { get; set; } = "inbox";
        public string? Title { get; set; }

        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var child = await output.GetChildContentAsync();
            output.TagName = "div";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.MergeClass("empty");
            output.Content.Clear();
            output.Content.AppendHtml($"<svg class=\"icon\" aria-hidden=\"true\" focusable=\"false\"><use href=\"#i-{Icon}\"></use></svg>");
            if (!string.IsNullOrWhiteSpace(Title))
                output.Content.AppendHtml("<div class=\"empty__title\">").Append(Title).AppendHtml("</div>");
            output.Content.AppendHtml(child);
        }
    }
}
