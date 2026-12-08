namespace IndaloaventurApp.Web.Client.Infrastructure.Licenses;

using IndaloaventurApp.SharedUI.Abstractions.Licenses;
using Microsoft.JSInterop;

public sealed class FederativeLicenseReportDownload(IJSRuntime jsRuntime) : IFederativeLicenseReportDownload
{
    public async Task DownloadAsync(byte[] content, CancellationToken cancellationToken = default)
        => await jsRuntime.InvokeVoidAsync("indaloLicenseReport.download", cancellationToken, content);
}
