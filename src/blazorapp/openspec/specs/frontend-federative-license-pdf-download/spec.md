# frontend-federative-license-pdf-download Specification

## Purpose
Permitir la descarga autenticada del informe PDF de solicitudes de licencias federativas.

## Requirements

### Requirement: Acción de descarga en el listado administrativo

La vista de gestión de solicitudes MUST mostrar un botón accesible «Descargar informe PDF» junto al botón «Limpiar» de la zona de filtros. SHALL permitirlo a `Admin` o a quien tenga `FederativeLicenseManager` e `IsMember = true`, sin conceder otros permisos; el backend SHALL realizar la autorización definitiva. El botón SHALL ser de tipo no submit, funcionar con teclado y usar literales en español.

#### Scenario: Botón disponible para gestor socio
- **WHEN** un gestor socio abre correctamente el listado administrativo
- **THEN** el cliente SHALL mostrar el botón de descarga junto a «Limpiar» sin ofrecer gestión de usuarios o inventario por ese rol

#### Scenario: Administrador no socio
- **WHEN** un administrador con `IsMember = false` abre correctamente el listado
- **THEN** el cliente SHALL permitirle descargar el informe

#### Scenario: Usuario sin capacidad
- **WHEN** un usuario que no cumple la política intenta acceder a la gestión o solicitar la descarga
- **THEN** el cliente SHALL impedir la operación y la API SHALL seguir siendo la autoridad de autorización

### Requirement: Informe correspondiente a los filtros aplicados

El cliente MUST solicitar el PDF con la última consulta de listado que terminó correctamente, incluidos `userId`, `temporada` y `estado` aplicados, omitiendo filtros no informados. SHALL no usar ediciones pendientes de aplicar. El botón SHALL permanecer deshabilitado durante cargas del listado y hasta que exista una carga correcta; si una carga falla SHALL permanecer deshabilitado hasta una nueva carga correcta. Un listado vacío obtenido correctamente SHALL permitir descargar el informe vacío. La descarga SHALL consultar los datos actuales del backend, sin garantizar una instantánea del listado anterior.

#### Scenario: Filtros combinados aplicados
- **WHEN** el usuario aplica correctamente filtros de usuario, temporada y estado y pulsa el botón
- **THEN** el cliente SHALL enviar los tres filtros aplicados al endpoint del informe

#### Scenario: Valores editados sin aplicar
- **WHEN** el usuario modifica un filtro sin pulsar «Aplicar» y solicita el informe
- **THEN** el cliente SHALL utilizar los filtros del último listado cargado correctamente

#### Scenario: Limpiar filtros
- **WHEN** el usuario pulsa «Limpiar», el listado sin filtros carga correctamente y solicita el informe
- **THEN** el cliente SHALL solicitar el PDF sin parámetros de filtro

#### Scenario: Acceso con usuario inicial
- **WHEN** la vista abre con un `userId` inicial y carga correctamente el listado
- **THEN** la descarga SHALL incluir ese filtro mientras continúe aplicado

#### Scenario: Fallo al cargar el listado
- **WHEN** falla la carga inicial o una recarga del listado
- **THEN** el cliente SHALL deshabilitar la descarga hasta que otra carga se complete correctamente

#### Scenario: Listado vacío
- **WHEN** el listado se carga correctamente sin coincidencias y el usuario solicita el informe
- **THEN** el cliente SHALL solicitar y descargar el PDF válido de cero resultados

### Requirement: Descarga autenticada y control de concurrencia

El cliente MUST invocar `GET /api/licencias-federativas/admin/solicitudes/informe.pdf` con la sesión vigente mediante la cabecera `Authorization`. SHALL descargar un resultado exitoso no vacío de tipo `application/pdf` con nombre `solicitudes-licencias-federativas.pdf`. Mientras la operación esté en curso SHALL indicar el progreso, impedir nuevas descargas y bloquear acciones de filtro o recarga que alteren el contexto visible; SHALL restaurar los controles al finalizar o fallar. SHALL liberar las URL y recursos temporales de descarga y no SHALL almacenar el PDF ni el token en la URL, logs o almacenamiento persistente de la aplicación.

#### Scenario: Descarga satisfactoria
- **WHEN** el backend devuelve `200` con un PDF no vacío
- **THEN** el navegador SHALL iniciar la descarga con el nombre indicado y el cliente SHALL liberar los recursos temporales

#### Scenario: Doble pulsación
- **WHEN** hay una descarga en curso y el usuario intenta iniciar otra o cambiar los filtros aplicados
- **THEN** el cliente SHALL impedir la operación concurrente hasta que termine la descarga

#### Scenario: Respuesta no PDF
- **WHEN** una respuesta exitosa tiene tipo distinto de `application/pdf` o cuerpo vacío
- **THEN** el cliente SHALL mostrar un error y no SHALL iniciar una descarga con contenido inválido

### Requirement: Errores seguros y sesión

El cliente MUST mostrar mensajes de error en español sin datos técnicos o personales y SHALL conservar el listado y los borradores de cambio de estado cuando falle la descarga. Ante `401` o sesión inválida SHALL cerrar la sesión local y redirigir al inicio; ante `403` SHALL conservar la sesión y mostrar un mensaje de permisos. Los errores de validación, red, tiempo de espera e interoperabilidad SHALL no producir descargas falsas y SHALL permitir reintentar. Una cancelación solicitada SHALL no presentarse como éxito ni como fallo de red.

#### Scenario: Sesión revocada
- **WHEN** la descarga recibe `401 Unauthorized`
- **THEN** el cliente SHALL limpiar la sesión local, redirigir al inicio y no descargar un archivo

#### Scenario: Permiso denegado
- **WHEN** la descarga recibe `403 Forbidden`
- **THEN** el cliente SHALL conservar la sesión y el listado, mostrar el error de permisos y no descargar un archivo

#### Scenario: Error de red o navegador
- **WHEN** falla la petición o la interoperabilidad de descarga
- **THEN** el cliente SHALL mostrar un error en español, conservar el listado y permitir volver a intentarlo
