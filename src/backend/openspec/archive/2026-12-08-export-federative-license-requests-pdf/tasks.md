## 1. Contrato y consulta

- [x] 1.1 Definir el modelo de lectura del informe y la consulta con los filtros, orden y multiplicidad del listado; relacionar usuario, ficha, tarifa y tipo sin perder solicitudes sin ficha.
- [x] 1.2 Cubrir mediante pruebas la equivalencia con el listado para todos los filtros, filtros combinados, resultados vacíos, varias solicitudes diarias, ausencia de ficha y correo de Identity distinto del de ficha.

## 2. PDF

- [x] 2.1 Seleccionar una biblioteca PDF compatible con .NET 9 y su licencia, fijar la dependencia e implementar el generador detrás de una abstracción de Application.
- [x] 2.2 Generar título, etiquetas y datos solicitados en español, `No disponible` por campo ausente y mensaje para cero resultados; respetar caracteres españoles y datos largos sin truncar.
- [x] 2.3 Verificar con un lector o extractor PDF real que el documento es válido, extraíble y completo en una y varias páginas, incluidos datos largos, varias solicitudes y resultados vacíos.

## 3. API y seguridad

- [x] 3.1 Exponer el endpoint GET de descarga con la política `FederativeLicenseManagement`, filtros existentes, `application/pdf`, nombre de archivo, cabeceras de no almacenamiento y cancelación; registrar la ruta en la matriz de autorización y documentar el contrato.
- [x] 3.2 Probar `Admin` no socio, gestor socio, gestor no socio, usuario sin privilegios, anónimo y token revocado; verificar que no se concede acceso general a fichas y que los filtros inválidos mantienen el contrato del listado.
- [x] 3.3 Probar fallos de consulta y generación, ausencia de datos personales en logs y que no se retorne un PDF parcial como éxito.

## 4. Integración y regresión

- [x] 4.1 Coordinar la implementación con los cambios activos de delegación y tipos de licencia sin alterar el contrato JSON del listado ni introducir cambios en el frontend.
- [x] 4.2 Ejecutar las pruebas relevantes y `dotnet test IndaloAventurApi.sln`; resolver regresiones y marcar cada tarea únicamente tras verificarla.
