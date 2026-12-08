using IndaloAventurApi.Application.Abstractions.LicenciasFederativas;
using Microsoft.AspNetCore.Identity;

namespace IndaloAventurApi.Infrastructure.Security;

public sealed class FederativeLicenseNotificationRecipients(UserManager<Usuario> userManager) : IFederativeLicenseNotificationRecipients
{
    public async Task<IReadOnlyCollection<string>> GetAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var users = await userManager.GetUsersInRoleAsync(IdentityRoles.FederativeLicenseManager);
        return users.Select(user => user.Email?.Trim()).Where(email => !string.IsNullOrWhiteSpace(email))
            .Select(email => email!).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    }
}
