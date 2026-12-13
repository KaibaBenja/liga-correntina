# Revisión: Resultados y partidos (`dotnet/`)

## Resumen ejecutivo
La implementación cumple con la historia de usuario (`HU-1`), los endpoints solicitados, el plan técnico y los estándares de `general.md` y `dotnet.md`. El principal faltante es cobertura de tests en `CA-2` (solo se prueba `local == visitante` y no se verifica que el partido rechazado no se guarde) y algunos casos borde de límites y desempate de ordenamiento.

---

## 1. Historias de usuario

| ID | Estado | E2E que la prueba | Observaciones |
|---|---|---|---|
| **HU-1** | Cumplida | `HU1_cargar_resultado_y_verlo_al_consultar_el_equipo` (`PartidosTests.cs:70-85`, `[Trait("Category", "E2E")]`) | Crea un partido vía `POST /partidos` y verifica que aparezca en `GET /equipos/boca-unidos/partidos` con el `id` autogenerado y los goles cargados. |

---

## 2. Criterios de aceptación

| ID | Estado | Test que lo prueba | Observaciones |
|---|---|---|---|
| **CA-1** | Cumplido | `CA1_crea_un_partido_valido_y_devuelve_201` (`PartidosTests.cs:11-26`) | Verifica `201 Created`, `Id == 13`, `Local` y `GolesLocal`. El código además devuelve `Location: /partidos/{id}` y el objeto completo. |
| **CA-2** | Parcial (en tests) / Cumplido (en código) | `CA2_rechaza_un_partido_invalido_con_400` (`PartidosTests.cs:28-40`) | En código están todas las validaciones y el retorno anticipado sin guardar. Sin embargo, el test solo prueba `local == visitante` y **no verifica que el partido no se haya guardado** ni cubre equipo inexistente, `fecha < 1`, goles negativos o nulos. |
| **CA-3** | Cumplido | `CA3_devuelve_los_partidos_de_un_equipo_ordenados` (`PartidosTests.cs:42-55`) | Verifica `200 OK`, cantidad (`3`) y orden `[1, 6, 9]` para `camba-cua` (cubre local jugado, visitante jugado y local sin jugar). |
| **CA-4** | Cumplido | `CA4_devuelve_404_si_el_equipo_no_existe` (`PartidosTests.cs:57-68`) | Verifica `404 Not Found` y `{ "error": "Equipo no encontrado" }`. |

---

## 3. T3 (prueba humana)
- **Marcada en `tasks.md`:** Sí (`[x] T3 **Prueba humana**`, línea 11).

---

## 4. Tareas de `tasks.md`
Todas las tareas (`T1` a `T5`) están marcadas `[x]` y coinciden con lo realizado:
- **T1:** Tests unitarios `CA1`–`CA4` presentes en `PartidosTests.cs`.
- **T2:** Implementación en `PartidosEndpoints.cs` y registro en `Program.cs`.
- **T3:** Marcada como completada.
- **T4:** Test E2E `HU1_...` presente con `[Trait("Category", "E2E")]`.
- **T5:** Sección `## Implementación` agregada en `dotnet/README.md` y estado de `spec.md` actualizado a `implementada`.

---

## 5. Cumplimiento de estándares (`general.md` y `dotnet.md`)

### Conteo real de líneas y límites

| Archivo / Elemento | Medición real | Límite | Estado |
|---|---:|---:|---|
| `PartidosEndpoints.cs` (archivo) | 68 líneas | 150 (`general.md`) | Cumple |
| `PartidosEndpoints` (clase) | 64 líneas (L3–L66) | 100 (`dotnet.md`) | Cumple |
| `MapPartidos` | 6 líneas, 3 params, anid. 0 | 20 / 3 / 2 | Cumple |
| `CrearPartido` | 12 líneas, 3 params, anid. 1 | 20 / 3 / 2 | Cumple |
| `ObtenerPartidosDeEquipo` | 13 líneas, 3 params, anid. 1 | 20 / 3 / 2 | Cumple |
| `ValidarNuevoPartido` | 13 líneas, 2 params, anid. 1 | 20 / 3 / 2 | Cumple |
| `ExisteEquipo` | 2 líneas, 2 params, anid. 0 | 20 / 3 / 2 | Cumple |
| `Program.cs` (archivo) | 44 líneas | 150 (`general.md`) | Cumple |
| `PartidosTests.cs` (archivo) | 86 líneas | 200 (`general.md`) | Cumple |
| `PartidosTests` (clase) | 78 líneas (L9–L86) | 100 (`dotnet.md`) | Cumple |
| Métodos de test (`CA1`–`CA4`, `HU1`) | 11–15 líneas, anid. 0 | 20 / 2 | Cumple |

### Reglas y arquitectura
- **Idioma y nombres:** Dominio en español sin tildes ni `ñ`, `PascalCase`/`camelCase`, rutas plurales en minúscula, nombres de tests `CA1_...` según `dotnet.md`. Cumple.
  - *Observación menor:* `ExisteEquipo` (`PartidosEndpoints.cs:64`) devuelve `bool` sin usar prefijo `es`/`tiene`/`hay` (`general.md`), aunque en C# es idiomático para un helper de búsqueda.
- **Arquitectura `dotnet.md`:** Minimal API con extensión `MapPartidos`, *file-scoped namespaces*, un único tipo público por archivo (`NuevoPartidoRequest` es `internal record`), `Program.cs` sin lógica agregada, validaciones en funciones puras (`ValidarNuevoPartido`, `ExisteEquipo`), nullable activo (`int?`), sin NuGets nuevos (`Liga.Api.csproj` y `Liga.Api.Tests.csproj` intactos). Cumple.
- **Códigos HTTP y errores:** `201 Created`, `400 Bad Request` y `404 Not Found` explícitos con `{ "error": "..." }` en español. Cumple.
- **Tests:** Estructura Arrange/Act/Assert, sin `if`/`for` en los tests, aislamiento mediante `await using var factory = new WebApplicationFactory<Program>()` por test, E2E marcado con `[Trait("Category", "E2E")]`. Cumple.

---

## 6. Casos borde sin test
1. `POST /partidos` con `local` inexistente o vacío/espacios.
2. `POST /partidos` con `visitante` inexistente o vacío/espacios.
3. `POST /partidos` con `fecha < 1` (ej. `0` o `-1`).
4. `POST /partidos` con `golesLocal < 0` o `golesVisitante < 0`.
5. `POST /partidos` con `golesLocal` o `golesVisitante` en `null` (u omitidos en el JSON).
6. Verificación explícita de que un `POST /partidos` inválido **no persiste** el partido en memoria (parte del *Entonces* de `CA-2`).
7. Valores límite válidos: `fecha = 1`, `golesLocal = 0`, `golesVisitante = 0`.
8. Desempate de ordenamiento por `id` en `GET /equipos/{id}/partidos` cuando dos partidos de un mismo equipo comparten `fecha` (`ThenBy(p => p.Id)` no se ejercita con las fechas 1, 2 y 3 de `camba-cua`).
9. Incremento consecutivo de `id` en múltiples `POST /partidos` seguidos (y caso lista inicial vacía -> `PrimerId = 1`).
10. `GET /equipos/{id}/partidos` para un equipo existente sin partidos (respuesta `200 OK` con `[]`).
11. `POST /partidos` con JSON inválido/body `null` (ASP.NET Core responde `400` por defecto sin formato `{ "error": "..." }`).

---

## 7. Código que existe solo para que un test pase
- Ninguno. No hay lógica artificial ni valores acoplados a los tests.

---

## 8. Cambios fuera del alcance de la spec
- Ninguno. Los cambios se limitan a `PartidosEndpoints.cs`, 1 línea de registro + `using` en `Program.cs`, `PartidosTests.cs`, `README.md` y el estado en `spec.md`.
- *Nota menor:* `dotnet/README.md` línea 20 conserva el texto original del enunciado (`Dónde: los dos endpoints en src/Liga.Api/Program.cs`), que difiere de la ubicación final elegida por estándar (`Endpoints/PartidosEndpoints.cs`).
