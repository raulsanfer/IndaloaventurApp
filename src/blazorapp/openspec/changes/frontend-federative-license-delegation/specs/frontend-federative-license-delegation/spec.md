## ADDED Requirements

### Requirement: Permiso de licencias en el detalle administrativo

El cliente MUST permitir a un administrador asignar y retirar `FederativeLicenseManager` desde el detalle de un usuario previamente socio. SHALL permitir retirar el rol a quien haya dejado de ser socio, conservar los demás roles y recargar el usuario tras guardar. El servidor SHALL decidir la autorización definitiva.

#### Scenario: Asignación por administrador
- **WHEN** un administrador activa y guarda el permiso de licencias de un socio existente
- **THEN** el cliente SHALL enviar los roles completos con `FederativeLicenseManager`, conservar los demás y recargar el usuario

#### Scenario: Retirada a un exsocio
- **WHEN** el usuario ya no es socio pero conserva el rol
- **THEN** el administrador SHALL poder retirarlo sin modificar los demás roles

#### Scenario: Guardado rechazado
- **WHEN** el servidor deniega el guardado
- **THEN** el cliente SHALL restaurar la selección confirmada y mostrar el error correspondiente

### Requirement: Navegación limitada a la gestión de licencias

El cliente MUST mostrar y permitir la página de gestión de licencias a `Admin` o a un socio con `FederativeLicenseManager`; el rol por sí solo SHALL no conceder gestión de usuarios o inventario. Al cambiar los propios roles o recibir 401 SHALL cerrar la sesión local.

#### Scenario: Gestor socio
- **WHEN** inicia sesión un socio con el rol de gestor de licencias
- **THEN** el cliente SHALL mostrar la opción de licencias sin habilitar usuarios ni inventario por ese rol

#### Scenario: Gestor no socio
- **WHEN** inicia sesión un usuario no administrador que tiene el rol pero no es socio
- **THEN** el cliente SHALL denegar la página de gestión de licencias

#### Scenario: Cambio del propio rol
- **WHEN** un administrador guarda un cambio de sus propios roles
- **THEN** el cliente SHALL cerrar la sesión local y navegar al inicio
