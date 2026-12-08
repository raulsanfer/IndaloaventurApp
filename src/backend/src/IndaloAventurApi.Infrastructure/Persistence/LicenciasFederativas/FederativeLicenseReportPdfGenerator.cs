using IndaloAventurApi.Application.Abstractions.LicenciasFederativas;
using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;
using PdfSharp.Fonts;

namespace IndaloAventurApi.Infrastructure.Persistence.LicenciasFederativas;

public sealed class FederativeLicenseReportPdfGenerator : IFederativeLicenseReportPdfGenerator
{
    static FederativeLicenseReportPdfGenerator()
    {
        GlobalFontSettings.FontResolver ??= new ReportFontResolver();
    }

    public byte[] Generate(IReadOnlyCollection<FederativeLicenseReportRow> rows, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var document = new Document();
        document.Styles["Normal"]!.Font.Name = "Lato";
        document.Styles["Normal"]!.Font.Size = 10;
        var section = document.AddSection();
        section.AddParagraph("Informe de solicitudes de licencias federativas").Format.Font.Size = 16;
        if (rows.Count == 0)
            section.AddParagraph("No hay solicitudes para los filtros seleccionados.");
        foreach (var row in rows)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var paragraph = section.AddParagraph();
            paragraph.Format.SpaceBefore = "0.4cm";
            Add(paragraph, "Nombre", row.Nombre);
            Add(paragraph, "Apellidos", row.Apellidos);
            Add(paragraph, "Dirección", row.Direccion);
            Add(paragraph, "DNI", row.Dni);
            Add(paragraph, "Correo electrónico", row.Email);
            Add(paragraph, "Teléfono", row.Tlf);
            Add(paragraph, "Temporada", row.Temporada.ToString());
            Add(paragraph, "Tipo", row.TipoLicencia);
            Add(paragraph, "Licencia", row.Licencia);
            Add(paragraph, "Categoría", row.Categoria);
        }
        cancellationToken.ThrowIfCancellationRequested();
        var renderer = new PdfDocumentRenderer { Document = document };
        renderer.RenderDocument();
        cancellationToken.ThrowIfCancellationRequested();
        using var stream = new MemoryStream();
        renderer.PdfDocument.Save(stream, false);
        return stream.ToArray();
    }

    private static void Add(Paragraph paragraph, string label, string? value)
    {
        var text = string.IsNullOrWhiteSpace(value) ? "No disponible" : value;
        var positions = System.Globalization.StringInfo.ParseCombiningCharacters(text);
        paragraph.AddText($"{label}: ");
        for (var index = 0; index < positions.Length; index += 22)
        {
            if (index > 0) paragraph.AddLineBreak();
            var end = Math.Min(index + 22, positions.Length);
            var endOffset = end == positions.Length ? text.Length : positions[end];
            paragraph.AddText(text[positions[index]..endOffset]);
        }
        paragraph.AddLineBreak();
    }

    private sealed class ReportFontResolver : IFontResolver
    {
        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic) => new("report-font");

        public byte[] GetFont(string faceName)
        {
            using var source = typeof(FederativeLicenseReportPdfGenerator).Assembly.GetManifestResourceStream(
                "IndaloAventurApi.Infrastructure.Fonts.Lato-Regular.ttf")
                ?? throw new InvalidOperationException("No se encuentra la fuente del informe.");
            using var buffer = new MemoryStream();
            source.CopyTo(buffer);
            return buffer.ToArray();
        }
    }
}
