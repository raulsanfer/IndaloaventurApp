## ADDED Requirements

### Requirement: Asignación administrativa del rol a socios existentes

El sistema MUST aprovisionar `FederativeLicenseManager` y permitir únicamente a `Admin` asignarlo o retirarlo mediante la gestión de usuarios existente. Una nueva asignación SHALL requerir que el usuario ya exista y tenga `IsMember = true` antes de la operación. La validación SHALL cubrir creación y actualización y rechazar la operación sin cambios parciales. El rol SHALL aparecer en el detalle y en un nuevo JWT y SHALL poder asignarse a varios usuarios.

#### Scenario: Asignación a varios socios
- **WHEN** un administrador asigna el rol a dos usuarios que ya son socios
- **THEN** el sistema SHALL guardar el rol para ambos y mostrarlo en sus detalles y nuevos tokens

#### Scenario: Usuario aún no socio
- **WHEN** un administrador intenta añadir el rol a un usuario cuyo `IsMember` persistido es `false`, incluso si solicita cambiarlo a `true` en la misma operación
- **THEN** el sistema SHALL rechazar la operación sin modificar el usuario ni sus roles

#### Scenario: Alta con rol delegado
- **WHEN** se intenta crear un usuario nuevo con el rol delegado
- **THEN** el sistema SHALL rechazar el alta sin crear el usuario

#### Scenario: Asignación por usuario no administrador
- **WHEN** un usuario sin `Admin` intenta gestionar roles de otro usuario
- **THEN** el sistema SHALL denegar la operación

### Requirement: Visibilidad y límites de la delegación

El cliente MUST ofrecer al administrador la asignación y retirada del rol desde el detalle y SHALL mostrar la opción de gestión de licencias a `Admin` o a quien tenga `FederativeLicenseManager` e `IsMember = true`. El rol por sí solo SHALL no conceder gestión de usuarios ni inventario. Los cambios de rol o socio MUST invalidar sesiones anteriores mediante el mecanismo vigente.

#### Scenario: Navegación para gestor socio
- **WHEN** un gestor socio inicia sesión
- **THEN** el cliente SHALL mostrar la opción de gestión de licencias sin habilitar la gestión de usuarios o inventario por ese rol

#### Scenario: Retirada o pérdida de socio
- **WHEN** se retira el rol o se cambia `IsMember` a `false`
- **THEN** el sistema SHALL invalidar el token anterior y denegar el acceso delegado en una nueva sesión, salvo que el usuario sea `Admin`

### Requirement: Notificación a todos los gestores del rol

Tras persistir una solicitud válida, el sistema MUST resolver las cuentas con `FederativeLicenseManager` y enviar un aviso a cada dirección distinta no vacía, independientemente de otros roles o de `IsMember`. SHALL no enviar automáticamente al buzón fijo del club ni a administradores sin el rol. El aviso SHALL identificar al solicitante. Las direcciones duplicadas SHALL recibir un único aviso.

#### Scenario: Varios destinatarios
- **WHEN** se crea una solicitud y existen dos gestores con correos distintos y el buzón del club no pertenece a una cuenta con el rol
- **THEN** el sistema SHALL enviar un aviso a cada gestor y ninguno al buzón del club

#### Scenario: Cuenta del club con rol
- **WHEN** la dirección del club pertenece a una cuenta con el rol
- **THEN** el sistema SHALL incluirla entre los destinatarios

#### Scenario: Rol retirado
- **WHEN** un administrador retira el rol antes de una nueva solicitud
- **THEN** esa cuenta SHALL no recibir el aviso salvo que otra cuenta con el rol comparta la dirección

### Requirement: Fallos de notificación no revierten la solicitud

El sistema MUST conservar la solicitud persistida y devolver el resultado de creación aunque no existan destinatarios o falle la consulta o el envío. SHALL registrar la incidencia y continuar intentando los demás envíos cuando falle un destinatario individual. SHALL no utilizar destinatarios alternativos fijos.

#### Scenario: No hay gestores
- **WHEN** se crea una solicitud y no hay cuentas con el rol y correo utilizable
- **THEN** el sistema SHALL guardar la solicitud, registrar la ausencia y no enviar el aviso a una dirección alternativa

#### Scenario: Falla un envío individual
- **WHEN** falla el envío a un gestor y hay otros destinatarios
- **THEN** el sistema SHALL registrar el fallo, intentar los restantes y mantener la solicitud creada
