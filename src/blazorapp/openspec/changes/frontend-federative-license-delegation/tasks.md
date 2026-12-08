## 1. Delegación y acceso

- [x] 1.1 Añadir el control al detalle administrativo, preservar roles y manejar retirada, errores y cambio propio de sesión; verificar con pruebas de componente.
- [x] 1.2 Ampliar la capacidad de sesión y la navegación a gestores socios; verificar administrador, gestor socio, gestor no socio y separación de permisos.

## 2. Seguridad y documentación

- [x] 2.1 Probar rutas de error, sesión inválida y denegación de acceso; confirmar que el servidor sigue autorizando las operaciones.
- [ ] 2.2 Revisar si afecta a `docs/architecture` o `docs/features`, actualizar si procede y verificar con `docfx docs/docfx.json`.
- [x] 2.3 Ejecutar pruebas del proyecto y registrar cualquier limitación del entorno.

Verificación: `dotnet test IndaloaventurApp.sln --no-restore`: 319 pruebas correctas. `docfx` no está disponible en el entorno; queda pendiente la tarea 2.2.
