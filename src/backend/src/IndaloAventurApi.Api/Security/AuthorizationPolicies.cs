using IndaloAventurApi.Application.Abstractions.Security;
using IndaloAventurApi.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;

namespace IndaloAventurApi.Api.Security;

/// <summary>
/// Define los nombres y el registro centralizado de las politicas de autorizacion de la API.
/// </summary>
public static class AuthorizationPolicies
{
    /// <summary>
    /// Politica para cualquier usuario autenticado.
    /// </summary>
    public const string Authenticated = "Authenticated";
    /// <summary>
    /// Politica reservada a administradores.
    /// </summary>
    public const string Admin = "Admin";
    /// <summary>
    /// Politica para administradores con autenticacion reciente.
    /// </summary>
    public const string AdminWithRecentAuthentication = "AdminWithRecentAuthentication";
    /// <summary>
    /// Politica para usuarios con rol de miembro tecnico o administrador.
    /// </summary>
    public const string MemberOrAdmin = "MemberOrAdmin";
    /// <summary>
    /// Politica para usuarios autenticados marcados como socios.
    /// </summary>
    public const string ClubMember = "ClubMember";
    /// <summary>
    /// Politica para administradores y socios delegados para gestionar el inventario.
    /// </summary>
    public const string InventoryManagement = "InventoryManagement";
    /// <summary>Administradores y socios gestores de licencias federativas.</summary>
    public const string FederativeLicenseManagement = "FederativeLicenseManagement";

    /// <summary>
    /// Construye la configuracion de politicas que se registra en ASP.NET Core.
    /// </summary>
    /// <returns>Accion que registra las politicas sobre <see cref="AuthorizationOptions"/>.</returns>
    public static Action<AuthorizationOptions> Configure()
    {
        return options =>
        {
            options.AddPolicy(Authenticated, policy => policy.RequireAuthenticatedUser());
            options.AddPolicy(Admin, policy => policy.RequireRole(IdentityRoles.Admin));
            options.AddPolicy(AdminWithRecentAuthentication, policy =>
            {
                policy.RequireRole(IdentityRoles.Admin);
                policy.RequireAssertion(context =>
                {
                    var value = context.User.FindFirst(AuthClaimNames.AuthenticationTime)?.Value;
                    if (!long.TryParse(value, out var unixTime))
                    {
                        return false;
                    }

                    var authenticationTime = DateTimeOffset.FromUnixTimeSeconds(unixTime);
                    var elapsed = DateTimeOffset.UtcNow - authenticationTime;
                    return elapsed >= TimeSpan.Zero && elapsed <= TimeSpan.FromMinutes(5);
                });
            });
            options.AddPolicy(MemberOrAdmin, policy => policy.RequireRole(IdentityRoles.Admin, IdentityRoles.Member));
            options.AddPolicy(ClubMember, policy =>
            {
                policy.RequireAuthenticatedUser();
                policy.RequireClaim(AuthClaimNames.IsMember, bool.TrueString.ToLowerInvariant());
            });
            options.AddPolicy(InventoryManagement, policy =>
            {
                policy.RequireAuthenticatedUser();
                policy.RequireAssertion(context => context.User.CanManageInventory());
            });
            options.AddPolicy(FederativeLicenseManagement, policy =>
            {
                policy.RequireAuthenticatedUser();
                policy.RequireAssertion(context => context.User.IsInRole(IdentityRoles.Admin) ||
                    (context.User.IsInRole(IdentityRoles.FederativeLicenseManager) &&
                     context.User.HasClaim(AuthClaimNames.IsMember, "true")));
            });
        };
    }
}
