## 1. Identidad y asignación

- [ ] 1.1 Aprovisionar `FederativeLicenseManager` y verificar su presencia en detalle de usuario y JWT.
- [x] 1.2 Validar antes de mutar que solo se añada el rol a usuarios previamente existentes con `IsMember = true`; cubrir alta, edición, asignación simultánea de socio y ausencia de cambios parciales.
- [ ] 1.3 Verificar que solo `Admin` gestiona roles, que se permiten varios gestores y que retirada o cambio de socio invalidan los tokens anteriores.

## 2. Autorización de licencias

- [x] 2.1 Añadir la política `Admin OR (FederativeLicenseManager AND IsMember)` y aplicarla al listado y cambio de estado; actualizar la matriz de autorización.
- [ ] 2.2 Probar administrador no socio, gestor socio, gestor no socio y usuarios sin rol en ambas operaciones; comprobar que no se concede gestión de usuarios ni inventario y se conservan filtros y validaciones.

## 3. Notificaciones

- [ ] 3.1 Resolver desde Identity las direcciones de usuarios con el rol mediante una abstracción, deduplicadas y sin vacías; retirar el destinatario fijo de licencias.
- [x] 3.2 Enviar avisos individualmente tras persistir, registrar ausencia o fallos y continuar con los demás destinatarios sin revertir la solicitud.
- [ ] 3.3 Probar varios gestores, direcciones duplicadas, cuenta del club con y sin rol, retirada, usuario con rol que deja de ser socio, ausencia de gestores, error de consulta y fallo de un envío.

## 4. Cliente y verificación

- [x] 4.1 Coordinar acceso al proyecto Blazor hermano y actualizar el detalle de usuario para asignar o retirar el rol solo por Admin a socios existentes; verificar interacción y errores del backend.
- [x] 4.2 Mostrar la opción de gestión de licencias según la política y comprobar que el rol no habilita navegación de usuarios o inventario.
- [ ] 4.3 Ejecutar pruebas pertinentes de backend y cliente, incluida la auditoría de autorización y `dotnet test IndaloAventurApi.sln`; marcar cada tarea solo tras su verificación.
