using FluentValidation;
using IndaloAventurApi.Application.Abstractions.Cqrs;
using IndaloAventurApi.Application.Abstractions.LicenciasFederativas;
using IndaloAventurApi.Application.Abstractions.Persistence;
using IndaloAventurApi.Domain.LicenciasFederativas;
using Dapper;
using MediatR;

namespace IndaloAventurApi.Application.Features.LicenciasFederativas.GetFederativeLicenseReport;

public sealed record GetFederativeLicenseReportQuery(Guid? UserId, int? Temporada, EstadoSolicitudLicenciaFederativa? Estado) : IQuery<byte[]>;

public sealed class GetFederativeLicenseReportQueryValidator : AbstractValidator<GetFederativeLicenseReportQuery>
{
    public GetFederativeLicenseReportQueryValidator() => RuleFor(x => x.Temporada).GreaterThan(0).When(x => x.Temporada.HasValue);
}

public sealed class GetFederativeLicenseReportQueryHandler(IQueryConnectionFactory connections, IFederativeLicenseReportPdfGenerator generator)
    : IRequestHandler<GetFederativeLicenseReportQuery, byte[]>
{
    public async Task<byte[]> Handle(GetFederativeLicenseReportQuery request, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT f.Nombre, f.Apellidos, f.Direccion, f.Dni, u.Email, f.Tlf,
                   s.Temporada, tipo.Nombre AS TipoLicencia, t.Licencia, t.Categoria
            FROM SolicitudesLicenciasFederativas s
            INNER JOIN TarifasLicenciasFederativas t ON t.Id = s.TarifaLicenciaFederativaId
            INNER JOIN TiposLicencias tipo ON tipo.Id = t.TipoLicenciaId
            LEFT JOIN AspNetUsers u ON u.Id = s.UserId
            LEFT JOIN FichasSocio f ON f.UserId = s.UserId
            WHERE (@UserId IS NULL OR s.UserId = @UserId)
              AND (@Temporada IS NULL OR s.Temporada = @Temporada)
              AND (@Estado IS NULL OR s.Estado = @Estado)
            ORDER BY s.FechaCreacionUtc DESC, s.Id DESC
            """;
        try
        {
            using var connection = await connections.CreateOpenConnectionAsync(cancellationToken);
            var rows = await connection.QueryAsync<FederativeLicenseReportRow>(new CommandDefinition(sql,
                new { request.UserId, request.Temporada, Estado = request.Estado.HasValue ? (int?)request.Estado.Value : null },
                cancellationToken: cancellationToken));
            cancellationToken.ThrowIfCancellationRequested();
            return generator.Generate(rows.ToArray(), cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception)
        {
            // Una excepción del generador puede incluir datos personales; no propagarla a los logs HTTP.
            throw new Exception("No se pudo generar el informe de licencias federativas.");
        }
    }
}
