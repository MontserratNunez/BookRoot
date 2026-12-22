using Microsoft.AspNetCore.Razor.TagHelpers;

namespace BookDiary.TagHelpers
{
    internal static class TagHelperExtensions
    {
        /// <summary>Añade las clases del componente conservando las que el autor puso en la etiqueta (p. ej. class="mb-4").</summary>
        public static void MergeClass(this TagHelperOutput output, string componentClasses)
        {
            var existing = output.Attributes.TryGetAttribute("class", out var attr) ? attr.Value?.ToString() : null;
            output.Attributes.SetAttribute("class", string.IsNullOrWhiteSpace(existing) ? componentClasses : $"{componentClasses} {existing}");
        }
    }
}
