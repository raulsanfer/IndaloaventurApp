## 1. Contrato y descarga web

- [x] 1.1 Extender el servicio y el cliente administrativo para solicitar el PDF autenticado con la misma serialización de filtros que el listado; validar estado, tipo y contenido y gestionar cancelación y errores sin exponer datos personales.
- [x] 1.2 Implementar una abstracción de descarga en SharedUI y su adaptador web que use el nombre acordado, gestione recursos temporales y no persista token ni documento; verificar éxito, errores y liberación.
- [x] 1.3 Probar cliente HTTP con filtros individuales, combinados, vacíos e iniciales; autorización, `401`, `403`, `400`, errores de red, cancelación, respuesta no PDF y cuerpo vacío.

## 2. Vista y experiencia

- [x] 2.1 Añadir el botón junto a «Limpiar», literales localizados y estilos SCSS adaptables; mantener control accesible y `type="button"`.
- [x] 2.2 Registrar por separado la última consulta cargada correctamente y usarla para el informe; gestionar carga fallida, filtros editados sin aplicar, limpiar, usuario inicial y resultado vacío.
- [x] 2.3 Mostrar progreso y errores en español, impedir operaciones concurrentes, conservar listado y borradores ante fallo, y tratar `401` y `403` según sesión; probar escenarios con componentes.

## 3. Seguridad, documentación y validación

- [x] 3.1 Revisar las reglas de `security.md` para autorización, protección del PDF y token, fallos y liberación de recursos; verificar que el servidor sigue autorizando la descarga y que no se filtran datos en logs o almacenamiento.
- [x] 3.2 Revisar el impacto en `docs/architecture` y `docs/features`, actualizar la documentación y los comentarios XML de contratos públicos cuando proceda y verificar con `docfx docs/docfx.json`.
- [x] 3.3 Ejecutar las pruebas relevantes de componentes, cliente y descarga y `dotnet test IndaloaventurApp.sln`; marcar tareas solo tras su verificación y registrar cualquier limitación del entorno.

Verificación: 340 pruebas de Blazor correctas; DocFX sin errores ni avisos; limpieza del recurso temporal verificada en éxito y fallos con Node.js.

