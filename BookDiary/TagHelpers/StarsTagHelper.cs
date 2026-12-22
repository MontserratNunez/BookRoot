using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Globalization;

namespace BookDiary.TagHelpers
{
    /// <summary>
    /// Valoración en estrellas con texto accesible.
    /// <br-stars value="4.5" /> → ★★★★★ (4,5) con aria-label "Valoración: 4,5 de 5 estrellas".
    /// </summary>
    [HtmlTargetElement("br-stars")]
    public class StarsTagHelper : TagHelper
    {
        public double? Value { get; set; }
        public int Max { get; set; } = 5;
        /// <summary>Muestra el número junto a las estrellas.</summary>
        public bool ShowValue { get; set; }
        public bool Large { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            if (Value is null || Value <= 0)
            {
                output.TagName = "span";
                output.TagMode = TagMode.StartTagAndEndTag;
                output.MergeClass("text-muted small");
                output.Content.SetContent("Sin valorar");
                return;
            }

            var max = Math.Max(1, Max);
            var value = Math.Min(Value.Value, max);
            var filled = (int)Math.Round(value, MidpointRounding.AwayFromZero);
            var text = value.ToString("0.#", CultureInfo.InvariantCulture).Replace('.', ',');

            output.TagName = "span";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.MergeClass(Large ? "stars stars--lg" : "stars");
            output.Attributes.SetAttribute("role", "img");
            output.Attributes.SetAttribute("aria-label", $"Valoración: {text} de {max} estrellas");
            output.Content.SetContent(new string('★', filled));
            if (filled < max)
                output.Content.AppendHtml("<span class=\"stars__off\">").Append(new string('★', max - filled)).AppendHtml("</span>");
            if (ShowValue)
                output.Content.AppendHtml(" <span class=\"text-muted\" aria-hidden=\"true\">").Append(text).AppendHtml("</span>");
        }
    }
}
