using Microsoft.AspNetCore.Razor.TagHelpers;

namespace BookDiary.TagHelpers
{
    /// <summary>
    /// Avatar con respaldo de inicial.
    /// <br-avatar src="@url" name="demo" size="lg" />
    /// Es decorativo por defecto (alt vacío): el nombre del usuario ya suele estar en el texto cercano.
    /// </summary>
    [HtmlTargetElement("br-avatar")]
    public class AvatarTagHelper : TagHelper
    {
        public string? Src { get; set; }
        public string? Name { get; set; }
        /// <summary>sm | md (por defecto) | lg | xl</summary>
        public string Size { get; set; } = "md";
        public string? Alt { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var css = "avatar";
            if (!Size.Equals("md", StringComparison.OrdinalIgnoreCase)) css += $" avatar--{Size.ToLowerInvariant()}";

            if (!string.IsNullOrWhiteSpace(Src))
            {
                output.TagName = "img";
                output.TagMode = TagMode.SelfClosing;
                output.MergeClass(css);
                output.Attributes.SetAttribute("src", Src);
                output.Attributes.SetAttribute("alt", Alt ?? "");
                output.Attributes.SetAttribute("loading", "lazy");
                return;
            }

            var initial = string.IsNullOrWhiteSpace(Name) ? "?" : char.ToUpperInvariant(Name!.Trim()[0]).ToString();
            output.TagName = "span";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.MergeClass(css + " avatar--initial");
            if (string.IsNullOrEmpty(Alt)) output.Attributes.SetAttribute("aria-hidden", "true");
            else output.Attributes.SetAttribute("role", "img");
            if (!string.IsNullOrEmpty(Alt)) output.Attributes.SetAttribute("aria-label", Alt);
            output.Content.SetContent(initial);
        }
    }
}
