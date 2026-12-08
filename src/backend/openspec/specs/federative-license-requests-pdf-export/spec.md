# federative-license-requests-pdf-export Specification

## Purpose
TBD

## Requirements

### Requirement: Descarga autorizada del informe PDF

El sistema MUST ofrecer `GET /api/licencias-federativas/admin/solicitudes/informe.pdf` para `Admin` o para usuarios con `FederativeLicenseManager` e `IsMember = true`, mediante la misma política que el listado administrativo. La respuesta exitosa SHALL contener un PDF válido con `Content-Type: application/pdf` y `Content-Disposition: attachment` con nombre `solicitudes-licencias-federativas.pdf`. El sistema SHALL impedir el almacenamiento de la respuesta en caché y SHALL no conceder acceso general a fichas de terceros.

#### Scenario: Gestor socio descarga el informe
- **WHEN** un usuario autenticado con el rol de gestor de licencias e `IsMember = true` solicita la descarga
- **THEN** el sistema SHALL devolver `200 OK` con el PDF como archivo adjunto y los encabezados indicados

#### Scenario: Administrador no socio descarga el informe
- **WHEN** un usuario autenticado con rol `Admin` e `IsMember = false` solicita la descarga
- **THEN** el sistema SHALL autorizar la descarga

#### Scenario: Gestor no socio o usuario sin privilegio
- **WHEN** un usuario autenticado que no es `Admin` y no cumple conjuntamente rol de gestor y condición de socio solicita la descarga
- **THEN** el sistema SHALL responder `403 Forbidden` sin devolver datos personales

#### Scenario: Solicitud anónima o sesión revocada
- **WHEN** una petición no presenta una sesión válida o presenta un token revocado
- **THEN** el sistema SHALL responder `401 Unauthorized` sin devolver el documento

### Requirement: Selección coherente con el listado administrativo

El informe MUST aceptar los mismos filtros opcionales `userId`, `temporada` y `estado`, con los mismos tipos, validaciones y combinación que el listado administrativo. SHALL incluir todas las solicitudes coincidentes al ejecutar la descarga, con el mismo orden y multiplicidad que el listado para el mismo estado de datos. Sin filtros SHALL incluir todas las solicitudes. Una consulta con filtros inválidos SHALL responder con el contrato de error del listado y no generar un informe.

#### Scenario: Descarga sin filtros
- **WHEN** un usuario autorizado solicita el informe sin filtros
- **THEN** el PDF SHALL contener una entrada por cada solicitud del listado sin filtros

#### Scenario: Filtros combinados
- **WHEN** un usuario autorizado solicita el informe con usuario, temporada y estado válidos
- **THEN** el PDF SHALL contener únicamente las solicitudes que cumplan simultáneamente los tres filtros

#### Scenario: Solicitudes múltiples de un usuario
- **WHEN** existen varias solicitudes de día de la misma persona y temporada que cumplen los filtros
- **THEN** el PDF SHALL incluir una entrada independiente por cada solicitud y SHALL conservar el orden del listado

#### Scenario: Filtros inválidos
- **WHEN** se solicita el informe con un filtro inválido según el contrato del listado
- **THEN** el sistema SHALL devolver el mismo tipo de error de validación en español y no SHALL devolver un PDF exitoso

#### Scenario: Sin coincidencias
- **WHEN** no hay solicitudes que cumplan los filtros
- **THEN** el sistema SHALL devolver un PDF válido con el mensaje `No hay solicitudes para los filtros seleccionados.`

### Requirement: Contenido del informe por solicitud

Cada entrada del PDF MUST mostrar nombre, apellidos, dirección, DNI y teléfono de la ficha del usuario, y correo electrónico de la cuenta Identity; SHALL mostrar además la temporada de la solicitud, el nombre del tipo, el nombre de la licencia y la categoría de su tarifa. El documento SHALL usar etiquetas en español, soportar caracteres españoles y presentar texto legible y extraíble. No SHALL incluir otros datos de la ficha como alergias, consentimientos o datos bancarios.

#### Scenario: Datos completos
- **WHEN** una solicitud tiene usuario, ficha y tarifa con datos disponibles
- **THEN** su entrada SHALL mostrar los seis datos personales y los cuatro datos de licencia correspondientes a esa solicitud

#### Scenario: Ficha inexistente o campo vacío
- **WHEN** una solicitud coincidente no tiene ficha o alguno de sus datos personales está vacío
- **THEN** el PDF SHALL conservar la entrada y mostrar `No disponible` para cada campo personal ausente

#### Scenario: Correo de ficha distinto del de Identity
- **WHEN** el correo de la ficha difiere del correo de la cuenta Identity
- **THEN** el informe SHALL mostrar el correo de Identity, igual que el listado administrativo

#### Scenario: Contenido largo o informe de varias páginas
- **WHEN** los datos requieren más espacio que una página o contienen campos largos y caracteres españoles
- **THEN** el PDF SHALL mostrar todos los registros y campos completos y legibles en una o más páginas

### Requirement: Tratamiento seguro de la generación

El sistema MUST generar el documento sin persistirlo como archivo del servidor, SHALL evitar registrar datos personales o el contenido del PDF y SHALL propagar la cancelación. Si ocurre un fallo de consulta o generación, SHALL no devolver como éxito un PDF parcial.

#### Scenario: Fallo durante la generación
- **WHEN** falla la consulta o generación antes de completar el documento
- **THEN** el sistema SHALL devolver una respuesta de error controlada sin exponer datos internos ni un PDF parcial como éxito
