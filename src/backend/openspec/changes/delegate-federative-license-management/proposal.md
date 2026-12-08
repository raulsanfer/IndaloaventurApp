## Why

El club necesita delegar la gestión de licencias federativas en socios sin concederles administración general y dirigir los avisos a quienes realizan esa gestión.

## What Changes

- Incorporar el rol `FederativeLicenseManager`, asignable y revocable solo por `Admin` a usuarios previamente socios desde su detalle.
- Permitir a los gestores socios consultar solicitudes y actualizar su estado, manteniendo el acceso del administrador y sin conceder gestión de usuarios o inventario.
- Enviar avisos de nuevas solicitudes exclusivamente a todas las cuentas con el rol, en lugar del destinatario fijo del club.
- Adaptar el detalle de usuario y la navegación del cliente.

## Capabilities

### New Capabilities

- `federative-license-management-delegation`: asignación del rol, límites de acceso y destinatarios de los avisos.

### Modified Capabilities

- `admin-federative-license-status-management`: acceso delegado al listado y cambio de estado.

## Impact

Identity, JWT, autorización, gestión de usuarios, solicitudes y correo de la API. El cliente Blazor hermano requiere cambios de detalle y navegación. Se deja de usar `FederativeLicenseRequestsTo` para estos avisos; no se prevé migración de esquema.
