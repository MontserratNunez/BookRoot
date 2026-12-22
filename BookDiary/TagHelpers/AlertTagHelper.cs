using Microsoft.AspNetCore.Razor.TagHelpers;

namespace BookDiary.TagHelpers
{
    /// <summary>
    /// Alerta con icono. <br-alert type="ok" dismissible>Libro añadido.</br-alert>
    /// type: ok | error | warning | info. Los errores usan role="alert"; el resto role="status".
    /// </summary>
    [HtmlTargetElement("br-alert")]
    public class AlertTagHelper : TagHelper
    {
        /// <summary>ok (por defecto) | error | warning | info</summary>
        public string Type { get; set; } = "ok";
        public bool Dismissible { get; set; }

        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var child = await output.GetChildContentAsync();
            var (bootstrap, icon, role) = Type.ToLowerInvariant() switch
            {
                "error" => ("danger", "i-alert", "alert"),
                "warning" => ("warning", "i-alert", "status"),
                "info" => ("info", "i-info", "status"),
                _ => ("success", "i-check", "status")
            };

            output.TagName = "div";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.MergeClass($"alert alert-{bootstrap}" + (Dismissible ? " alert-dismissible fade show" : ""));
            output.Attributes.SetAttribute("role", role);
            output.Content.Clear();
            output.Content.AppendHtml($"<svg class=\"icon\" aria-hidden=\"true\" focusable=\"false\"><use href=\"#{icon}\"></use></svg><div>");
            output.Content.AppendHtml(child);
            output.Content.AppendHtml("</div>");
            if (Dismissible)
                output.Content.AppendHtml("<button type=\"button\" class=\"btn-close\" data-bs-dismiss=\"alert\" aria-label=\"Cerrar\"></button>");
        }
    }
}
