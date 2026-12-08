namespace IndaloaventurApp.Frontend.Tests.Features.Licenses;

using Bunit;
using IndaloaventurApp.SharedUI.Abstractions.Licenses;
using IndaloaventurApp.SharedUI.Abstractions.Session;
using IndaloaventurApp.SharedUI.Components.Settings;
using IndaloaventurApp.SharedUI.Models.Auth;
using IndaloaventurApp.SharedUI.Models.Common;
using IndaloaventurApp.SharedUI.Models.Licenses;
using IndaloaventurApp.SharedUI.Resources;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;

public sealed class AdminFederativeLicenseManagementViewTests : BunitContext
{
    private sealed class FailingDownload : IFederativeLicenseReportDownload
    {
        public Task DownloadAsync(byte[] content, CancellationToken cancellationToken = default) => throw new InvalidOperationException();
    }

    [Fact]
    public void Informe_ErrorConservaBorradorYListado()
    {
        var session = new RecordingSessionService();
        session.SetSession(new AuthSession("token", "Bearer", 3600, false, ["Admin"]));
        var item = new AdminFederativeLicenseRequest(Guid.NewGuid(), Guid.NewGuid(), "socio@club.es", 2026,
            "Pendiente", DateTime.UtcNow, 1, "A", "Adulto", "Andalucía", 45m, null, 1, "Completa");
        var service = new RecordingAdminFederativeLicenseService
        {
            GetFederativeLicensesHandler = (_, _) => Task.FromResult(ServiceResult<IReadOnlyList<AdminFederativeLicenseRequest>>.Success([item])),
            GetReportHandler = (_, _) => Task.FromResult(ServiceResult<byte[]>.Failure(new ServiceError("licenses.admin_forbidden", "error")))
        };
        Services.AddSingleton<ISessionService>(session);
        Services.AddSingleton<IAdminFederativeLicenseService>(service);
        Services.AddSingleton<IFederativeLicenseReportDownload>(new RecordingLicenseReportDownload());
        Services.AddSingleton<IStringLocalizer<SharedTexts>, TestStringLocalizer<SharedTexts>>();
        var cut = Render<AdminFederativeLicenseManagementView>();
        cut.WaitForAssertion(() => Assert.Contains("socio@club.es", cut.Markup));
        cut.Find("select.select-sm").Change("Confirmada");
        cut.Find("#federative-license-report").Click();
        cut.WaitForAssertion(() => Assert.Contains("settings_federative_licenses_report_forbidden", cut.Markup));
        Assert.Contains("socio@club.es", cut.Markup);
        Assert.False(cut.Find("button.btn.btn-sm.btn-outline").HasAttribute("disabled"));
    }

    [Fact]
    public void Informe_ErrorDelNavegadorPermiteReintentar()
    {
        var session = new RecordingSessionService();
        session.SetSession(new AuthSession("token", "Bearer", 3600, false, ["Admin"]));
        var service = new RecordingAdminFederativeLicenseService();
        Services.AddSingleton<ISessionService>(session);
        Services.AddSingleton<IAdminFederativeLicenseService>(service);
        Services.AddSingleton<IFederativeLicenseReportDownload>(new FailingDownload());
        Services.AddSingleton<IStringLocalizer<SharedTexts>, TestStringLocalizer<SharedTexts>>();
        var cut = Render<AdminFederativeLicenseManagementView>();
        cut.WaitForAssertion(() => Assert.False(cut.Find("#federative-license-report").HasAttribute("disabled")));
        cut.Find("#federative-license-report").Click();
        cut.WaitForAssertion(() => Assert.Contains("settings_federative_licenses_report_error", cut.Markup));
        Assert.False(cut.Find("#federative-license-report").HasAttribute("disabled"));
    }
    [Fact]
    public void Informe_DeshabilitaAccionesMientrasSeGenera()
    {
        var session = new RecordingSessionService();
        session.SetSession(new AuthSession("token", "Bearer", 3600, false, ["Admin"]));
        var pending = new TaskCompletionSource<ServiceResult<byte[]>>();
        var service = new RecordingAdminFederativeLicenseService { GetReportHandler = (_, _) => pending.Task };
        Services.AddSingleton<ISessionService>(session);
        Services.AddSingleton<IAdminFederativeLicenseService>(service);
        Services.AddSingleton<IFederativeLicenseReportDownload>(new RecordingLicenseReportDownload());
        Services.AddSingleton<IStringLocalizer<SharedTexts>, TestStringLocalizer<SharedTexts>>();
        var cut = Render<AdminFederativeLicenseManagementView>();
        cut.WaitForAssertion(() => Assert.False(cut.Find("#federative-license-report").HasAttribute("disabled")));
        cut.Find("#federative-license-report").Click();
        cut.WaitForAssertion(() =>
        {
            Assert.True(cut.Find("#federative-license-report").HasAttribute("disabled"));
            Assert.True(cut.Find("#federative-license-user-filter").HasAttribute("disabled"));
            Assert.Contains("settings_federative_licenses_report_loading", cut.Markup);
        });
        pending.SetResult(ServiceResult<byte[]>.Success([1, 2, 3]));
        cut.WaitForAssertion(() => Assert.False(cut.Find("#federative-license-report").HasAttribute("disabled")));
    }
    [Fact]
    public void Informe_UtilizaFiltrosAplicadosYPermiteListadoVacio()
    {
        var target = Guid.NewGuid();
        var session = new RecordingSessionService();
        session.SetSession(new AuthSession("token", "Bearer", 3600, true, ["FederativeLicenseManager"]));
        var service = new RecordingAdminFederativeLicenseService();
        var download = new RecordingLicenseReportDownload();
        Services.AddSingleton<ISessionService>(session);
        Services.AddSingleton<IAdminFederativeLicenseService>(service);
        Services.AddSingleton<IFederativeLicenseReportDownload>(download);
        Services.AddSingleton<IStringLocalizer<SharedTexts>, TestStringLocalizer<SharedTexts>>();
        var cut = Render<AdminFederativeLicenseManagementView>(p => p.Add(x => x.InitialUserId, target));
        cut.WaitForAssertion(() => Assert.False(cut.Find("#federative-license-report").HasAttribute("disabled")));
        cut.Find("#federative-license-season-filter").Input("2026");
        cut.Find("#federative-license-report").Click();
        cut.WaitForAssertion(() => Assert.Equal(target, service.LastReportQuery!.UserId));
        Assert.Null(service.LastReportQuery!.Temporada);
        Assert.Equal(new byte[] { 1, 2, 3 }, download.Content);
        cut.Find("form").Submit();
        cut.WaitForAssertion(() => Assert.Equal(2026, service.LastQuery!.Temporada));
        cut.Find("#federative-license-report").Click();
        cut.WaitForAssertion(() => Assert.Equal(2026, service.LastReportQuery!.Temporada));
        cut.FindAll(".settings-federative-licenses__actions button")[1].Click();
        cut.WaitForAssertion(() => Assert.Null(service.LastQuery!.UserId));
        cut.Find("#federative-license-report").Click();
        cut.WaitForAssertion(() => Assert.Null(service.LastReportQuery!.UserId));
        Assert.Null(service.LastReportQuery!.Temporada);
    }

    [Fact]
    public void Informe_SinListadoCorrectoNoSePuedeDescargar()
    {
        var session = new RecordingSessionService();
        session.SetSession(new AuthSession("token", "Bearer", 3600, false, ["Admin"]));
        var service = new RecordingAdminFederativeLicenseService
        {
            GetFederativeLicensesHandler = (_, _) => Task.FromResult(ServiceResult<IReadOnlyList<AdminFederativeLicenseRequest>>.Failure(new ServiceError("failed", "error")))
        };
        Services.AddSingleton<ISessionService>(session);
        Services.AddSingleton<IAdminFederativeLicenseService>(service);
        Services.AddSingleton<IFederativeLicenseReportDownload>(new RecordingLicenseReportDownload());
        Services.AddSingleton<IStringLocalizer<SharedTexts>, TestStringLocalizer<SharedTexts>>();
        var cut = Render<AdminFederativeLicenseManagementView>();
        cut.WaitForAssertion(() => Assert.True(cut.Find("#federative-license-report").HasAttribute("disabled")));
        Assert.Null(service.LastReportQuery);
    }

    [Theory]
    [InlineData("auth.session_invalid", true)]
    [InlineData("licenses.admin_forbidden", false)]
    public void Informe_GestionaErroresDeAutorizacion(string code, bool signsOut)
    {
        var session = new RecordingSessionService();
        session.SetSession(new AuthSession("token", "Bearer", 3600, false, ["Admin"]));
        var service = new RecordingAdminFederativeLicenseService
        {
            GetReportHandler = (_, _) => Task.FromResult(ServiceResult<byte[]>.Failure(new ServiceError(code, "error")))
        };
        Services.AddSingleton<ISessionService>(session);
        Services.AddSingleton<IAdminFederativeLicenseService>(service);
        Services.AddSingleton<IFederativeLicenseReportDownload>(new RecordingLicenseReportDownload());
        Services.AddSingleton<IStringLocalizer<SharedTexts>, TestStringLocalizer<SharedTexts>>();
        var cut = Render<AdminFederativeLicenseManagementView>();
        cut.WaitForAssertion(() => Assert.False(cut.Find("#federative-license-report").HasAttribute("disabled")));
        cut.Find("#federative-license-report").Click();
        cut.WaitForAssertion(() => Assert.Equal(signsOut ? 1 : 0, session.SignOutCallCount));
        if (!signsOut) Assert.Contains("settings_federative_licenses_report_forbidden", cut.Markup);
    }
    /// <summary>
    /// Covers scenario: admin federative license management view loads with initial user filter.
    /// </summary>
    [Fact]
    public void AdminFederativeLicenseManagementView_LoadsWithInitialUserFilter()
    {
        var adminUserId = Guid.Parse("6b46bb4c-9bff-43b9-b31d-5098b76f115e");
        var targetUserId = Guid.Parse("2a5c3c5a-6aa5-4bcc-b22e-ef6f6955366a");

        var sessionService = new RecordingSessionService();
        sessionService.SetSession(new AuthSession("token", "Bearer", 3600, false, new[] { "Admin" }, adminUserId));

        var service = new RecordingAdminFederativeLicenseService
        {
            GetFederativeLicensesHandler = (query, _) =>
            {
                Assert.Equal(targetUserId, query.UserId);
                return Task.FromResult(ServiceResult<IReadOnlyList<AdminFederativeLicenseRequest>>.Success(new[]
                {
                    new AdminFederativeLicenseRequest(
                        Guid.NewGuid(),
                        targetUserId,
                        "socio@club.es",
                        2026,
                        "Pendiente",
                        DateTime.UtcNow,
                        1,
                        "A",
                        "Adulto",
                        "Autonomico",
                        45m,
                        null, 1, "Completa")
                }));
            }
        };

        Services.AddSingleton<ISessionService>(sessionService);
        Services.AddSingleton<IAdminFederativeLicenseService>(service);
        Services.AddSingleton<IFederativeLicenseReportDownload>(new RecordingLicenseReportDownload());
        Services.AddSingleton<IStringLocalizer<SharedTexts>, TestStringLocalizer<SharedTexts>>();

        var cut = Render<AdminFederativeLicenseManagementView>(parameters => parameters.Add(x => x.InitialUserId, targetUserId));

        cut.WaitForAssertion(() =>
        {
            Assert.Contains("socio@club.es", cut.Markup);
            Assert.Equal(targetUserId, service.LastQuery!.UserId);
            Assert.Equal(targetUserId.ToString("D"), cut.Find("#federative-license-user-filter").GetAttribute("value"));
        });
    }

    /// <summary>
    /// Covers scenario: admin federative license management view updates status and reloads list.
    /// </summary>
    [Fact]
    public void AdminFederativeLicenseManagementView_UpdatesStatusAndReloadsList()
    {
        var adminUserId = Guid.Parse("6b46bb4c-9bff-43b9-b31d-5098b76f115e");
        var targetUserId = Guid.Parse("2a5c3c5a-6aa5-4bcc-b22e-ef6f6955366a");
        var requestId = Guid.Parse("a8d9cb45-7b4d-43e1-a658-1fd144f6b4ee");

        var sessionService = new RecordingSessionService();
        sessionService.SetSession(new AuthSession("token", "Bearer", 3600, false, new[] { "Admin" }, adminUserId));

        var currentItems = new List<AdminFederativeLicenseRequest>
        {
            new(
                requestId,
                targetUserId,
                "socio@club.es",
                2026,
                "Pendiente",
                DateTime.UtcNow,
                1,
                "A",
                "Adulto",
                "Autonomico",
                45m,
                null, 3, "Día", new DateOnly(2026,11,20), new DateOnly(2026,11,21))
        };
        var original = currentItems[0];
        var other = original with { Id = Guid.NewGuid(), FechaInicio = null, FechaFin = null };
        currentItems.Add(other);

        var service = new RecordingAdminFederativeLicenseService
        {
            GetFederativeLicensesHandler = (_, _) =>
                Task.FromResult(ServiceResult<IReadOnlyList<AdminFederativeLicenseRequest>>.Success(currentItems.ToArray())),
            UpdateFederativeLicenseStatusHandler = (request, _) =>
            {
                currentItems[0] = currentItems[0] with { Estado = request.Estado };
                return Task.FromResult(ServiceResult<AdminFederativeLicenseRequest>.Success(currentItems[0]));
            }
        };

        Services.AddSingleton<ISessionService>(sessionService);
        Services.AddSingleton<IAdminFederativeLicenseService>(service);
        Services.AddSingleton<IFederativeLicenseReportDownload>(new RecordingLicenseReportDownload());
        Services.AddSingleton<IStringLocalizer<SharedTexts>, TestStringLocalizer<SharedTexts>>();

        var cut = Render<AdminFederativeLicenseManagementView>();

        cut.WaitForAssertion(() => Assert.Contains("Pendiente", cut.Markup));

        cut.Find("select.select.select-bordered.select-sm").Change("Confirmada");
        cut.Find("button.btn.btn-sm.btn-outline").Click();

        cut.WaitForAssertion(() =>
        {
            Assert.NotNull(service.LastUpdateRequest);
            Assert.Equal(targetUserId, service.LastUpdateRequest!.UserId);
            Assert.Equal(requestId, service.LastUpdateRequest.SolicitudId);
            Assert.Equal("Confirmada", service.LastUpdateRequest.Estado);
            Assert.Equal(original with { Estado = "Confirmada" }, currentItems[0]);
            Assert.Equal(other, currentItems[1]);
            Assert.Equal(2, cut.FindAll(".settings-federative-licenses__list-item").Count);
            Assert.Contains("20/11/2026", cut.Markup);
            Assert.Contains("21/11/2026", cut.Markup);
            Assert.Equal(2, cut.FindAll("select.select-sm").Count);
            Assert.Contains("settings_federative_licenses_update_success", cut.Markup);
            Assert.Contains("Confirmada", cut.Markup);
        });
    }
}
