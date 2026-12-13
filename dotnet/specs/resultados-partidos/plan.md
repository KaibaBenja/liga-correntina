# Plan: Resultados y partidos

**Módulo:** `dotnet/`
**Spec:** `spec.md`

## Archivo de código
Ruta del único archivo de código que se toca (según el estándar del módulo):

- `dotnet/src/Liga.Api/Endpoints/PartidosEndpoints.cs` (más 1 línea de registro `app.MapPartidos(equipos, partidos);` en `dotnet/src/Liga.Api/Program.cs`).
- Tests: `dotnet/tests/Liga.Api.Tests/PartidosTests.cs`.

## Enfoque
- Exponer `MapPartidos(this WebApplication app, Equipo[] equipos, List<Partido> partidos)` en `PartidosEndpoints.cs` con *file-scoped namespace* `Liga.Api.Endpoints`.
- Separar la validación de entrada en funciones puras (`ValidarNuevoPartido`, `ExisteEquipo`) usando constantes con nombre para límites y mensajes en español.
- `POST /partidos` valida el request, calcula el próximo `id`, agrega el `Partido` a la lista en memoria y devuelve `Results.Created($"/partidos/{nuevo.Id}", nuevo)`.
- `GET /equipos/{id}/partidos` verifica existencia del equipo (`404 Not Found` con `{ error }` si no existe) y retorna los partidos filtrados y ordenados por `Fecha`, luego `Id`.

## Estándares que aplican
- `general.md`: dominio en español, sin tildes/ñ en identificadores, funciones <= 20 líneas y <= 3 parámetros, anidamiento <= 2, sin números/textos mágicos, un test por CA con ID en el nombre, un E2E para HU-1.
- `dotnet.md`: *file-scoped namespaces*, un tipo público por archivo (`PartidosEndpoints`), `Program.cs` sin lógica, validaciones en funciones puras, códigos HTTP explícitos (`201`, `400`, `404`) con `{ "error": "..." }`, endpoint <= 20 líneas, clase <= 100 líneas, sin NuGets nuevos.

## Riesgos y casos borde
- Concurrencia/aislamiento en tests: cada test usa su propia instancia de `WebApplicationFactory<Program>` (o no depende del estado mutado por otros tests) para cumplir independencia entre tests.
- Goles nulos en `POST /partidos`: el DTO usa `int?` para validar explícitamente y devolver `400 Bad Request` con `{ "error": "..." }` en lugar de un error genérico de deserialización.
