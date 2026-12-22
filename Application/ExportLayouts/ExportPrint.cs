namespace Application.ExportLayouts
{
    /// <summary>Reglas de impresión compartidas por todos los diseños de exportación del diario.</summary>
    public static class ExportPrint
    {
        public const string Css = @"
@media print {
    @page { margin: 14mm; }
    html, body { -webkit-print-color-adjust: exact; print-color-adjust: exact; }
    article, .book-card, .book-row, .year-heading, .month-title, h2, h3, h4 { break-inside: avoid; page-break-inside: avoid; }
    h2, h3 { break-after: avoid; page-break-after: avoid; }
    a { text-decoration: none; }
    * { animation: none !important; transition: none !important; }
}";
    }
}
