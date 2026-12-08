## Context

El listado `GET /api/licencias-federativas/admin/solicitudes` acepta `userId`, `temporada` y `estado`, y ordena por fecha de creación descendente y por identificador descendente. Su consulta devuelve `UserEmail`, `Temporada`, `Licencia`, `Categoria` y `TipoLicenciaNombre`, pero no los datos de identificación y contacto de `FichaSocio`. Esta se relaciona con `UserId` y contiene `Nombre`, `Apellidos`, `Direccion`, `Dni` y `Tlf`. Identity y la ficha mantienen sendos correos. El cambio activo de delegación ya introduce la política `FederativeLicenseManagement` y el cambio de tipos sustituye `MediaTemporada` por el tipo explícito.

## Goals / Non-Goals

**Goals:** generar un PDF descargable para la misma selección del listado, con todos los registros y campos solicitados; aplicar la autorización existente; preservar solicitudes sin ficha y evitar exponer información personal adicional.

**Non-Goals:** cambiar la interfaz Blazor, el listado JSON, los permisos de consulta de fichas, las reglas de negocio, el catálogo, o persistir o enviar informes. No se añade paginación ni un límite silencioso al informe.

## Decisions

### Contrato HTTP y filtros

Añadir `GET /api/licencias-federativas/admin/solicitudes/informe.pdf` con los mismos parámetros opcionales `userId`, `temporada` y `estado`, tipos y validaciones que el listado. Responder `200 OK`, `Content-Type: application/pdf` y `Content-Disposition: attachment` con nombre estable `solicitudes-licencias-federativas.pdf`. Los filtros ausentes incluyen todas las solicitudes; los filtros presentes se combinan con AND y se aplican antes de generar el documento. Invalidaciones y respuestas de error siguen el contrato del listado y usan ProblemDetails en español; no se devuelve un PDF parcial por filtros inválidos.

La descarga recoge los datos vigentes al ejecutarse, sin snapshot del listado que el cliente consultó anteriormente. La comparación con el listado se refiere a consultas efectuadas sobre el mismo estado de datos y con parámetros equivalentes. El orden, los empates y la multiplicidad son los mismos que en el listado: cada solicitud aparece una vez, incluso si un usuario tiene varias licencias de día.

### Datos y ausencia de ficha

Consultar conjuntamente solicitudes, tarifas y tipos, y relacionar usuario y ficha mediante joins que no eliminen solicitudes sin ficha o sin usuario. Obtener nombre, apellidos, dirección, DNI y teléfono de la ficha; obtener correo de `AspNetUsers.Email`, fuente del correo del usuario ya mostrada por el listado. No sustituir el correo por el de ficha cuando falte: indicar `No disponible`. Obtener temporada de la solicitud, tipo de `TipoLicencia.Nombre`, nombre de `TarifaLicenciaFederativa.Licencia` y categoría de la tarifa. Mostrar explícitamente `No disponible` en cada campo personal ausente o vacío, sin valores inventados. No incluir alergias, datos bancarios, consentimientos ni otros campos no solicitados.

Mantener una fuente compartida para filtros y orden, o cobertura de equivalencia entre ambas consultas si se implementan por separado. La consulta del informe tendrá su propio modelo de lectura, sin extender el JSON del listado ni el endpoint administrativo de fichas.

### Generación del documento

Implementar la generación detrás de una abstracción de Application con implementación en infraestructura. Elegir durante la implementación una biblioteca PDF mantenida y compatible con .NET 9 y con las condiciones de uso del proyecto, fijando versión y sin reproducir datos personales en logs. El documento incluirá título y encabezados en español, texto extraíble, caracteres españoles, un bloque o fila por solicitud y paginación que evite truncar u ocultar campos, incluso con valores largos. Si no hay resultados, generar un PDF válido con título y mensaje `No hay solicitudes para los filtros seleccionados.` La descarga no se persistirá en el servidor y usará cabeceras que eviten su almacenamiento en cachés compartidas o del cliente.

### Autorización y protección de datos

Reutilizar exactamente `FederativeLicenseManagement`: `Admin` o gestor de licencias socio. La exportación es una capacidad específica de solo lectura y no concede acceso a la consulta o edición general de fichas de terceros. La matriz de autorización debe cubrir la nueva ruta; sesiones anónimas o revocadas reciben `401` y usuarios autenticados sin la política reciben `403`. No registrar DNI, direcciones, teléfonos, correo ni contenido PDF. Propagar la cancelación en consulta y generación y no devolver documentos incompletos como éxito ante fallos.

## Risks / Trade-offs

- El PDF contiene datos personales de varias personas: limitar campos, acceso y caché; el cliente será responsable del archivo descargado.
- El correo de ficha puede diferir del de Identity: se usa expresamente el de Identity para coincidir con el listado administrativo.
- Los datos pueden cambiar entre listado y descarga: los filtros se recalculan al descargar, sin garantía de instantánea compartida.
- Los informes sin filtros pueden ser grandes: implementar paginación del PDF y pruebas de múltiples páginas; no truncar resultados ni introducir límites no comunicados.
- Las especificaciones activas de tipos y delegación aún no están archivadas: integrar con el estado final de ambas sin reintroducir `MediaTemporada` ni restricciones exclusivas a `Admin`.

## Migration Plan

Desplegar primero el backend con la política de delegación y el modelo de tipos ya disponibles; no se requiere migración de datos. El frontend podrá incorporar la descarga en un cambio posterior. La reversión consiste en retirar la ruta y el generador, sin modificar datos persistidos.
