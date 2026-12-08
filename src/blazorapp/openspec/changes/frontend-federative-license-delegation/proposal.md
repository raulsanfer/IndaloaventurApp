## Why

El club necesita que un administrador pueda delegar la gestión de solicitudes federativas en socios sin concederles otras facultades administrativas.

## What Changes

- Añadir al detalle administrativo del usuario la asignación y retirada del rol `FederativeLicenseManager`.
- Mostrar la gestión de licencias a administradores y socios con ese rol, usando las rutas y el contrato existentes.
- Conservar los demás roles y tratar de forma segura la revocación de sesiones y los errores.

## Capabilities

### New Capabilities

- `frontend-federative-license-delegation`: delegación y acceso a la gestión de licencias desde el cliente.

### Modified Capabilities

Ninguna.

## Impact

Detalle de usuarios, sesión, navegación de configuración, recursos españoles y pruebas de interfaz. El backend sigue siendo la autoridad de permisos. No se modifica el contrato HTTP.
