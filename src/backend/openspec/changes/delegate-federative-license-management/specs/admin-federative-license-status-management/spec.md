## MODIFIED Requirements

### Requirement: El sistema MUST permitir que un usuario con rol Admin consulte y filtre todas las solicitudes de licencia federativa
El sistema MUST exponer una consulta autenticada para `Admin` o para usuarios con `FederativeLicenseManager` e `IsMember = true`, para recuperar todas las solicitudes. La consulta SHALL admitir filtros opcionales al menos por `UserId`, `Temporada` y `Estado`, y cada resultado SHALL incluir propietario, temporada, estado, fecha de creación y datos de tarifa, con al menos `Licencia`, `Categoria`, `Territorio`, `MediaTemporada`, `PrecioClub` y `PrecioIndependiente`, respetando la evolución del contrato de tarifas vigente.

#### Scenario: Administrador consulta y filtra
- **WHEN** un administrador consulta las solicitudes con filtros válidos o sin filtros
- **THEN** el sistema SHALL devolver las solicitudes correspondientes, aunque el administrador no sea socio

#### Scenario: Gestor socio consulta solicitudes
- **WHEN** un usuario con `FederativeLicenseManager` e `IsMember = true` consulta el listado con filtros válidos
- **THEN** el sistema SHALL devolver las solicitudes correspondientes con el mismo contrato aplicable a `Admin`

#### Scenario: Usuario sin autorización consulta solicitudes
- **WHEN** un usuario que no es `Admin` y no cumple ambos requisitos de gestor y socio consulta el listado
- **THEN** el sistema SHALL responder `403 Forbidden`

### Requirement: El sistema MUST permitir que un usuario con rol Admin actualice el estado de una solicitud de licencia federativa
El sistema MUST exponer un endpoint autenticado para `Admin` o para usuarios con `FederativeLicenseManager` e `IsMember = true`, que actualice únicamente el `Estado` de una solicitud existente. El contrato SHALL admitir solamente estados soportados y SHALL no permitir cambios sobre `UserId`, `Temporada` ni `TarifaLicenciaFederativaId`.

#### Scenario: Administrador o gestor socio actualiza el estado
- **WHEN** un administrador o un gestor socio envía una actualización válida de una solicitud existente
- **THEN** el sistema SHALL persistir el nuevo estado y devolver la representación actualizada

#### Scenario: Usuario sin autorización intenta actualizar
- **WHEN** un usuario que no es `Admin` y no cumple ambos requisitos de gestor y socio intenta actualizar el estado
- **THEN** el sistema SHALL responder `403 Forbidden`

#### Scenario: Estado inválido
- **WHEN** un usuario autorizado envía un estado no soportado
- **THEN** el sistema SHALL rechazar la operación con un error de validación en español
