## Context

`Member` es un rol técnico; `IsMember` identifica al socio real. La delegación de inventario ya utiliza roles, una política compuesta y revocación de JWT. Las dos operaciones administrativas de licencias están restringidas a `Admin`. La solicitud se guarda antes de enviar el aviso al correo fijo; los errores de envío no revierten la solicitud. El cliente Blazor está en un directorio hermano fuera del ámbito de escritura actual.

## Goals / Non-Goals

**Goals:** delegar acceso revocable a las operaciones administrativas de solicitudes, habilitar su navegación y avisar a todos los titulares del rol.

**Non-Goals:** otorgar acceso a usuarios, inventario o mantenimiento del catálogo; cambiar el autoservicio; garantizar entrega mediante cola o reintentos.

## Decisions

1. Aprovisionar `FederativeLicenseManager` en Identity y reutilizar la lista `Roles` y JWT. Solo `Admin` puede asignarlo o retirarlo. Para añadirlo se comprueba que el usuario ya existía y tenía `IsMember = true` antes de la operación; rechazar el alta con el rol y la conversión simultánea a socio y gestor sin cambios parciales. La retirada está siempre permitida.
2. Aplicar `Admin OR (FederativeLicenseManager AND IsMember=true)` al listado y cambio de estado y a la visibilidad de la opción en el cliente. El administrador conserva acceso sin ser socio. Al cambiar roles o condición de socio se invalida el token con el mecanismo de security stamp existente. Perder la condición de socio suspende el acceso delegado, sin retirar automáticamente el rol.
3. Resolver los destinatarios desde Identity en el momento de la solicitud mediante una abstracción de aplicación e implementación de infraestructura. Incluir todas las cuentas con el rol, independientemente de otros roles o de `IsMember`, deduplicando direcciones y omitiendo las vacías. La pérdida de condición de socio no detiene los avisos hasta que Admin retire el rol. Enviar por separado a cada dirección, sin copia fija al club ni a administradores; la cuenta del club solo recibe si tiene el rol.
4. Conservar el envío de mejor esfuerzo tras guardar: registrar ausencia de destinatarios, fallo de consulta o fallo de envío sin revertir la solicitud. Un error individual no impide intentar los demás destinatarios.
5. El cliente presenta el rol en el detalle para administradores y muestra la opción de licencias según la política. El backend valida siempre. La implementación del cliente requiere acceso de escritura al proyecto hermano.

## Risks / Trade-offs

- Puede haber solicitudes sin aviso si no hay gestores o falla el correo: registrar incidencias y asignar gestores antes de desplegar.
- Un exsocio con el rol aún recibe avisos hasta que Admin lo retire; esto mantiene el criterio explícito de destinatarios por rol.
- Validar antes de mutar Identity y probar ausencia de cambios parciales.
- La experiencia completa requiere coordinar cambios del cliente fuera de este directorio.

## Migration Plan

Desplegar backend y cliente coordinadamente, asignar el rol a socios gestores y verificar varias cuentas. Para revertir, restaurar la política y el destinatario configurado de la versión anterior; las asignaciones del nuevo rol quedan inertes.
