using IndaloAventurApi.Application.Abstractions.LicenciasFederativas;
using IndaloAventurApi.Infrastructure.Persistence.LicenciasFederativas;
using UglyToad.PdfPig;

namespace IndaloAventurApi.IntegrationTests;

public sealed class FederativeLicensePdfTests
{
    [Fact]
    public void GeneraPdfLegibleConMultiplesPaginasYCampos()
    {
        var rows = Enumerable.Range(1, 25).Select(i => new FederativeLicenseReportRow
        {
            Nombre = $"Ángela{i}", Apellidos = "Muñoz", Direccion = "Calle del Río 12",
            Dni = "12345678Z", Email = "socia@club.test", Tlf = "600123456", Temporada = 2026,
            TipoLicencia = "Día", Licencia = "Montaña", Categoria = "Mayores"
        }).ToArray();
        var data = new FederativeLicenseReportPdfGenerator().Generate(rows, CancellationToken.None);
        using var pdf = PdfDocument.Open(data);
        Assert.True(pdf.NumberOfPages > 1);
        var content = string.Join(" ", pdf.GetPages().Select(page => page.Text));
        Assert.Contains("Ángela1", content);
        Assert.Contains("Ángela25", content);
        Assert.Contains("Muñoz", content);
        Assert.Contains("12345678Z", content);
        Assert.Contains("socia@club.test", content);
        Assert.Contains("Montaña", content);
    }

    [Fact]
    public void GeneraPdfVacioLegible()
    {
        var data = new FederativeLicenseReportPdfGenerator().Generate([], CancellationToken.None);
        using var pdf = PdfDocument.Open(data);
        Assert.Contains("Nohaysolicitudesparalosfiltrosseleccionados.", pdf.GetPage(1).Text);
    }

    [Fact]
    public void CamposLargosNoSalenDeLaPagina()
    {
        var address = new string('W', 220);
        var data = new FederativeLicenseReportPdfGenerator().Generate([new FederativeLicenseReportRow { Direccion = address, Temporada = 2026 }], CancellationToken.None);
        using var pdf = PdfDocument.Open(data);
        var letters = pdf.GetPages().SelectMany(page => page.Letters.Select(letter => (letter, page.Width))).ToArray();
        Assert.Equal(220, letters.Count(item => item.letter.Value == "W"));
        Assert.All(letters, item => Assert.InRange(item.letter.GlyphRectangle.Right, 0, item.Width));
    }
}
