using Microsoft.AspNetCore.Razor.TagHelpers;

namespace BookDiary.TagHelpers
{
    /// <summary>
    /// Portada de libro con respaldo en CSS.
    /// <br-cover title="Dune" author="Frank Herbert" src="@url" size="md" />
    /// Con <c>src</c> muestra la imagen; sin él, dibuja una portada de color estable derivada del título.
    /// </summary>
    [HtmlTargetElement("br-cover")]
    public class BookCoverTagHelper : TagHelper
    {
        private static readonly string[] Variants = { "wine", "rust", "plum", "moss", "brown", "ochre" };

        public string? Title { get; set; }
        public string? Author { get; set; }
        public string? Src { get; set; }
        /// <summary>sm | md (por defecto) | lg</summary>
        public string Size { get; set; } = "md";
        /// <summary>Fuerza un color (wine, rust, plum, moss, brown, ochre). Si no, se deduce del título.</summary>
        public string? Variant { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var title = string.IsNullOrWhiteSpace(Title) ? "Libro" : Title!.Trim();

            if (!string.IsNullOrWhiteSpace(Src))
            {
                output.TagName = "img";
                output.TagMode = TagMode.SelfClosing;
                output.MergeClass("cover-img");
                output.Attributes.SetAttribute("src", Src);
                output.Attributes.SetAttribute("alt", $"Portada de {title}");
                output.Attributes.SetAttribute("loading", "lazy");
                output.Attributes.SetAttribute("decoding", "async");
                return;
            }

            var variant = !string.IsNullOrWhiteSpace(Variant) ? Variant!.ToLowerInvariant() : PickVariant(title);
            var css = $"cover cover--{variant}";
            if (Size.Equals("sm", StringComparison.OrdinalIgnoreCase)) css += " cover--sm";
            else if (Size.Equals("lg", StringComparison.OrdinalIgnoreCase)) css += " cover--lg";

            output.TagName = "div";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.MergeClass(css);
            output.Attributes.SetAttribute("role", "img");
            output.Attributes.SetAttribute("aria-label", string.IsNullOrWhiteSpace(Author) ? $"Portada de {title}" : $"Portada de {title}, de {Author}");
            output.Content.AppendHtml("<div class=\"cover__title\">").Append(title).AppendHtml("</div>");
            if (!string.IsNullOrWhiteSpace(Author))
                output.Content.AppendHtml("<div class=\"cover__author\">").Append(Author!.Trim()).AppendHtml("</div>");
        }

        /// <summary>Color estable: el mismo título siempre da el mismo color (no usa string.GetHashCode, que cambia por proceso).</summary>
        public static string PickVariant(string title)
        {
            var sum = 0;
            foreach (var ch in title) sum += ch;
            return Variants[sum % Variants.Length];
        }
    }
}
