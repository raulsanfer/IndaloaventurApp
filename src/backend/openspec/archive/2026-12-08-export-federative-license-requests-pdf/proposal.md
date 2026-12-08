## Why

Las personas responsables de licencias necesitan descargar un informe de las solicitudes para tramitar las licencias federativas con los datos del solicitante y de la tarifa elegida. El listado administrativo actual no proporciona un documento descargable ni todos los datos personales requeridos.

## What Changes

- Añadir a la API una descarga PDF de las solicitudes administrativas, con o sin los filtros existentes de usuario, temporada y estado.
- Incluir por cada solicitud nombre, apellidos, dirección, DNI, correo electrónico y teléfono del usuario; y temporada, tipo, nombre y categoría de la licencia.
- Restringir la descarga a la misma política que protege el listado de licencias: `Admin` o `FederativeLicenseManager` con `IsMember = true`.
- Mantener en el informe las solicitudes que carezcan de ficha de socio y señalar los datos personales no disponibles.

## Capabilities

### New Capabilities

- `federative-license-requests-pdf-export`: consulta y descarga de un informe PDF de solicitudes federativas con los filtros y campos indicados.

### Modified Capabilities

Ninguna: la descarga se incorpora como capacidad nueva y no cambia el contrato existente del listado administrativo.

## Scope / Non-Goals

Solo backend: API, consulta, generación de PDF, autorización y pruebas. La interfaz, el botón de descarga y su especificación se abordarán en un cambio posterior. No se modifican solicitudes, fichas ni tarifas, ni se añaden filtros nuevos, envío por correo, almacenamiento permanente de informes o exportaciones en otros formatos.

## Impact

- API: nueva ruta de descarga y entrada en la matriz de autorización.
- Application e infraestructura: consulta de datos del informe y generación del documento; podría requerir una dependencia PDF compatible con el proyecto.
- Datos: lectura de solicitudes, tarifas, tipos, usuario de Identity y ficha de socio. El listado existente y sus DTO no necesitan exponer los nuevos datos personales.
- Dependencia: coordinar con los cambios activos `delegate-federative-license-management` y `add-federative-license-types`, que definen respectivamente la política de acceso y el tipo de licencia.
