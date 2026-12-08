namespace IndaloaventurApp.SharedUI.Abstractions.Licenses;

/// <summary>Inicia la descarga del informe de licencias en la plataforma cliente.</summary>
public interface IFederativeLicenseReportDownload
{
    /// <summary>Entrega el PDF al navegador para su descarga.</summary>
    Task DownloadAsync(byte[] content, CancellationToken cancellationToken = default);
}
