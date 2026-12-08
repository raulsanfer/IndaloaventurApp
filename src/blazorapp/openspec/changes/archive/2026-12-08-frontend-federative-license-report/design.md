## Context

La vista `AdminFederativeLicenseManagementView` presenta filtros de usuario, temporada y estado y botones para aplicar o limpiar. Los campos editados son independientes de la consulta usada para cargar la tabla; `_currentQuery` se asigna al iniciar `LoadAsync`, incluso antes de conocer su resultado. La pantalla puede abrirse con un `userId` inicial. La capacidad de sesión `CanAdministerFederativeLicenses` permite `Admin` o `FederativeLicenseManager` con `IsMember = true`; el backend vuelve a comprobar esta política. El endpoint de informe ya responde `application/pdf`, `Content-Disposition: attachment` y el nombre `solicitudes-licencias-federativas.pdf`, incluso cuando no hay coincidencias.

## Goals / Non-Goals

**Goals:** descarga coherente con el listado visible, con y sin filtros, y comportamiento seguro y accesible en escritorio y móvil. Mantener separación entre componentes SharedUI y dependencias del navegador.

**Non-Goals:** generación de PDF en Blazor, cambios del backend o sus permisos, selección de filas, persistencia del informe en la aplicación, o nuevas opciones de filtrado.

## Decisions

### Usar los filtros efectivamente aplicados

El botón se coloca en el mismo grupo de acciones, inmediatamente después de «Limpiar», con `type="button"` para no enviar el formulario. La descarga utiliza una copia de la última consulta de listado que terminó correctamente, no los campos editados que aún no se han aplicado. La carga inicial correcta conserva el filtro `userId` de navegación si existe. Tras «Limpiar» y su carga correcta, descarga sin filtros. Si la carga inicial o una recarga falla, o mientras se está cargando, el botón queda deshabilitado hasta que se complete una nueva carga correcta: no se exporta una consulta que no coincide con lo mostrado. Si el resultado correcto está vacío, el botón permanece habilitado y descarga el PDF vacío producido por el backend. Si el usuario edita campos tras una carga correcta, la descarga conserva los filtros aplicados; el texto de ayuda debe comunicar esta regla.

El conjunto de datos se consulta de nuevo al descargar y podría haber cambiado desde la carga de la tabla: no se promete una instantánea compartida. Durante la generación se inmoviliza la consulta capturada; bloquear la propia acción para evitar dobles envíos y evitar cambios de filtros o cargas concurrentes que hagan confusa la correspondencia con el listado. Restablecer controles en todos los resultados, salvo navegación por sesión inválida.

### Cliente HTTP y descarga

Extender `IAdminFederativeLicenseService` y `AdminFederativeLicenseApiClient` con una operación que acepte `AdminFederativeLicenseQuery` y un `CancellationToken`, reutilizando exactamente la serialización de filtros de listado para `userId`, `temporada` y `estado`. Enviar `GET /api/licencias-federativas/admin/solicitudes/informe.pdf` con el token de la sesión en `Authorization`, nunca en URL ni almacenamiento persistente. Comprobar éxito y `Content-Type: application/pdf` antes de iniciar la descarga; un cuerpo vacío, respuesta no PDF o error HTTP no debe guardarse como PDF. Propagar la cancelación y distinguirla de los errores de red.

Usar una abstracción de descarga inyectable en SharedUI y una implementación específica del navegador, siguiendo los mecanismos de interoperabilidad del proyecto. El archivo debe descargarse con el nombre fijo `solicitudes-licencias-federativas.pdf` del contrato de backend, sin confiar en nombres de ruta proporcionados externamente. Crear un Blob y URL temporal, iniciar la descarga y liberar la URL y los recursos temporales; no persistir contenido en localStorage, IndexedDB, caché de aplicación ni logs. Mantener los bytes solo el tiempo necesario. Una vez que el navegador acepte la solicitud de descarga, no afirmar que el archivo se haya guardado físicamente.

### Seguridad, errores y accesibilidad

Mantener la comprobación de capacidad de sesión existente y delegar la autorización final al backend. Con `401` o sesión inválida, limpiar sesión y redirigir como en el resto del proyecto; con `403`, conservar la sesión, mostrar error de permisos y no descargar. Mostrar errores en español sin datos internos para `400`, red, tiempo de espera, respuesta no PDF o fallo de interoperabilidad. Un fallo de informe no elimina ni modifica las filas o borradores de estado del listado; limpiar solo los mensajes de la operación anterior. La descarga no modifica solicitudes ni roles.

El botón y su estado de progreso deben tener nombre accesible, funcionar con teclado y no depender solo de color. Usar recursos de localización y clases SCSS, sin estilos inline ni JS acoplado a SharedUI. La revisión de seguridad debe cubrir control de acceso, sesión, datos personales, errores y liberación de recursos temporales.

## Risks / Trade-offs

- El PDF contiene datos personales; no se registra ni almacena dentro de la aplicación y se mantiene la autorización en el servidor.
- Mientras la consulta visible carga o falla no se descarga, para evitar asociar el PDF a una tabla no confirmada.
- Los datos pueden cambiar entre listado y descarga, ya que el backend aplica los filtros sobre el estado actual.
- El navegador puede rechazar la descarga o el usuario cancelarla; distinguir el fallo técnico observable de la decisión posterior del usuario.

## Migration Plan

Desplegar primero el backend con el endpoint PDF y la política de delegación; después desplegar el frontend. La reversión consiste en retirar el botón y la operación cliente sin cambios de datos ni migraciones.
