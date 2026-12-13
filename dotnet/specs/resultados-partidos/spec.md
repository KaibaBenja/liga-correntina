# Resultados y partidos

**Módulo:** `dotnet/`
**Estado:** implementada

## Problema
La API solo expone la lista de equipos y no permite registrar resultados de partidos ni consultar el historial de partidos de un equipo.

## Decisiones
- `POST /partidos` recibe `{ fecha, local, visitante, golesLocal, golesVisitante }`, autogenera `id` incremental y responde `201 Created` con el partido creado.
- `local` y `visitante` deben existir en la lista de equipos y ser distintos; si no, `400 Bad Request` con `{ "error": "..." }`.
- `fecha >= 1`, `golesLocal >= 0` y `golesVisitante >= 0` (ambos obligatorios); si no, `400 Bad Request` con `{ "error": "..." }`.
- `GET /equipos/{id}/partidos` devuelve todos los partidos del equipo (local o visitante, jugados y sin jugar) ordenados por `fecha` e `id` con `200 OK`.
- Si el equipo `{id}` no existe en `GET /equipos/{id}/partidos`, responde `404 Not Found` con `{ "error": "Equipo no encontrado" }`.
- La lógica vive en `src/Liga.Api/Endpoints/PartidosEndpoints.cs` (con validaciones en funciones puras) y solo se registra en `Program.cs`.

## Historias de usuario

| ID | Como | Quiero | Para |
|---|---|---|---|
| HU-1 | Administrador de la liga | cargar resultados de partidos y consultar los partidos de un equipo | mantener actualizado el fixture y ver la campaña de cada equipo |

## Criterios de aceptación

| ID | Historia | Dado | Cuando | Entonces |
|---|---|---|---|---|
| CA-1 | HU-1 | un partido válido con equipos existentes y distintos, fecha >= 1 y goles >= 0 | se envía `POST /partidos` | responde `201 Created` con el partido creado y un `id` autogenerado |
| CA-2 | HU-1 | un partido inválido (equipo inexistente, local igual a visitante, fecha < 1 o goles negativos/nulos) | se envía `POST /partidos` | responde `400 Bad Request` con `{ "error": "..." }` en español y no guarda el partido |
| CA-3 | HU-1 | un equipo existente (ej. `camba-cua`) | se consulta `GET /equipos/{id}/partidos` | responde `200 OK` con todos sus partidos (local o visitante, jugados y sin jugar) ordenados por `fecha` e `id` |
| CA-4 | HU-1 | un `id` de equipo inexistente | se consulta `GET /equipos/{id}/partidos` | responde `404 Not Found` con `{ "error": "Equipo no encontrado" }` |

## Fuera de alcance
- Persistencia en base de datos (todo es en memoria).
- Edición o eliminación de partidos existentes (`PUT`/`PATCH`/`DELETE`).
- Tabla de posiciones y estadísticas derivadas.
