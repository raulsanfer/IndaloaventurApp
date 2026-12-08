## Why

La gestión administrativa de licencias ya permite filtrar solicitudes y el backend dispone de un informe PDF, pero la vista todavía no ofrece una forma de descargarlo. Las personas responsables necesitan obtener el informe correspondiente al listado que están consultando.

## What Changes

- Añadir un botón «Descargar informe PDF» junto a «Limpiar» en la zona de filtros del listado administrativo de solicitudes.
- Solicitar al backend el PDF con los filtros aplicados al listado y entregarlo como descarga del navegador, también cuando el listado esté vacío o no haya filtros.
- Mantener la acción disponible para administradores y socios con el rol `FederativeLicenseManager`, respetando la autorización definitiva del backend.
- Informar en español de la generación y de posibles errores, impedir descargas simultáneas y mantener la sesión y el listado de acuerdo con el tipo de error.

## Capabilities

### New Capabilities

- `frontend-federative-license-pdf-download`: descarga autenticada del informe PDF desde los filtros del listado administrativo.

### Modified Capabilities

Ninguna: la nueva capacidad amplía la vista existente sin modificar los requisitos actuales del listado o del cambio de estado.

## Scope / Non-Goals

Solo frontend Blazor: vista, gestión del estado, cliente HTTP, descarga en navegador, recursos, documentación y pruebas. No se modifica la API ni el contenido del PDF, no se crean filtros nuevos ni se genera el documento en el cliente, y no se modifica el autoservicio de licencias.

## Impact

- `AdminFederativeLicenseManagementView`, su servicio de licencias y el cliente HTTP administrativo.
- Adaptador web para descarga segura de contenido binario, recursos en español y estilos SCSS existentes.
- Pruebas de componentes, sesión, cliente HTTP y descarga; documentación de la funcionalidad.
- Dependencia del endpoint del backend `GET /api/licencias-federativas/admin/solicitudes/informe.pdf` y del acceso delegado definido por `frontend-federative-license-delegation`.
