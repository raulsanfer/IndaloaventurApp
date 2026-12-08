namespace IndaloAventurApi.Application.Abstractions.LicenciasFederativas;

public sealed class FederativeLicenseReportRow
{
    public string? Nombre { get; set; }
    public string? Apellidos { get; set; }
    public string? Direccion { get; set; }
    public string? Dni { get; set; }
    public string? Email { get; set; }
    public string? Tlf { get; set; }
    public int Temporada { get; set; }
    public string TipoLicencia { get; set; } = string.Empty;
    public string Licencia { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
}

public interface IFederativeLicenseReportPdfGenerator
{
    byte[] Generate(IReadOnlyCollection<FederativeLicenseReportRow> rows, CancellationToken cancellationToken);
}
