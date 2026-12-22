using Microsoft.AspNetCore.Razor.TagHelpers;

namespace BookDiary.TagHelpers
{
    /// <summary>
    /// Insignia de logro con el arte real de /images/badges (proporción 5:6, nunca recortada).
    /// <br-medal src="/images/badges/badge-05.svg" name="Lector Constante" earned="@fecha" />
    /// Con <c>locked</c> se muestra atenuada y en gris. Sin <c>src</c> usa un disco de respaldo.
    /// </summary>
    [HtmlTargetElement("br-medal")]
    public class MedalTagHelper : TagHelper
    {
        public string? Src { get; set; }
        public string? Name { get; set; }
        /// <summary>Fecha en que se consiguió (opcional).</summary>
        public DateTime? Earned { get; set; }
        public bool Locked { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "div";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.MergeClass(Locked ? "medal medal--off" : "medal");

            // La imagen es decorativa (alt vacío): el nombre ya está visible justo debajo.
            if (!string.IsNullOrWhiteSpace(Src))
                output.Content.AppendHtml("<img class=\"medal__img\" alt=\"\" width=\"96\" height=\"115\" loading=\"lazy\" src=\"")
                              .Append(Src!).AppendHtml("\" />");
            else
                output.Content.AppendHtml("<span class=\"medal__disc\" aria-hidden=\"true\"><svg class=\"icon\" focusable=\"false\"><use href=\"#i-star\"></use></svg></span>");

            output.Content.AppendHtml("<div class=\"medal__name\">").Append(Name ?? "Logro").AppendHtml("</div>");
            if (Locked)
                output.Content.AppendHtml("<span class=\"sr-only\">(sin conseguir)</span>");
            else if (Earned is DateTime d)
                output.Content.AppendHtml("<time class=\"medal__date\" datetime=\"").Append(d.ToString("yyyy-MM-dd")).AppendHtml("\">")
                              .Append(d.ToString("d MMM yyyy", System.Globalization.CultureInfo.GetCultureInfo("es-ES"))).AppendHtml("</time>");
        }
    }
}
