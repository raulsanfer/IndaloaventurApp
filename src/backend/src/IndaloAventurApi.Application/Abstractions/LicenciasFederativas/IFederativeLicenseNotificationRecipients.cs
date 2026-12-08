namespace IndaloAventurApi.Application.Abstractions.LicenciasFederativas;

public interface IFederativeLicenseNotificationRecipients
{
    Task<IReadOnlyCollection<string>> GetAsync(CancellationToken cancellationToken);
}
