using System.Data;
using IndaloAventurApi.Application.Abstractions.LicenciasFederativas;
using IndaloAventurApi.Application.Abstractions.Persistence;
using IndaloAventurApi.Application.Features.LicenciasFederativas.GetFederativeLicenseReport;

namespace IndaloAventurApi.Application.Tests.LicenciasFederativas;

public sealed class FederativeLicenseReportFailureTests
{
    [Fact]
    public async Task FalloDeConsultaNoPropagaDatosPersonales()
    {
        var handler = new GetFederativeLicenseReportQueryHandler(new FailingConnection(), new NoGenerator());
        var error = await Assert.ThrowsAsync<Exception>(() => handler.Handle(new(null, null, null), CancellationToken.None));
        Assert.DoesNotContain("12345678Z", error.ToString());
        Assert.Null(error.InnerException);
    }

    [Fact]
    public async Task CancelacionSePropaga()
    {
        using var source = new CancellationTokenSource();
        source.Cancel();
        var handler = new GetFederativeLicenseReportQueryHandler(new CancelledConnection(), new NoGenerator());
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => handler.Handle(new(null, null, null), source.Token));
    }

    private sealed class FailingConnection : IQueryConnectionFactory
    {
        public Task<IDbConnection> CreateOpenConnectionAsync(CancellationToken token) => throw new Exception("DNI 12345678Z");
    }

    private sealed class CancelledConnection : IQueryConnectionFactory
    {
        public Task<IDbConnection> CreateOpenConnectionAsync(CancellationToken token) => Task.FromCanceled<IDbConnection>(token);
    }

    private sealed class NoGenerator : IFederativeLicenseReportPdfGenerator
    {
        public byte[] Generate(IReadOnlyCollection<FederativeLicenseReportRow> rows, CancellationToken token) => throw new InvalidOperationException();
    }
}
