## Context

El detalle administrativo ya gestiona `InventoryManager` mediante la actualización completa de roles y recarga posterior. El backend autoriza licencias a `Admin` o a `FederativeLicenseManager` con `IsMember = true` y exige que el destinatario sea socio antes de asignar el rol.

## Goals / Non-Goals

Permitir asignar o retirar el rol, acceder a licencias y respetar los errores y la invalidación de sesión. No se cambia el backend ni se concede acceso a usuarios o inventario por este rol.

## Decisions

El detalle mantiene los demás roles, email y condición de socio; solo permite añadir el rol a socios existentes y permite retirarlo incluso tras perder la condición de socio. Tras guardar recarga el usuario; si el administrador cambia sus propios roles o recibe 401, cierra sesión. La navegación y la página usan la regla de sesión existente ampliada a socios gestores. El servidor aplica la autorización definitiva y el cliente conserva el tratamiento existente de errores.

## Risks / Trade-offs

Un token anterior puede dejar de ser válido tras el cambio: la interfaz informa de que se requiere una nueva sesión. Las pruebas deben cubrir permiso, roles ajenos, acceso y denegación, además de errores HTTP.
