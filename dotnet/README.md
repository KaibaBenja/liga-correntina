# .NET: resultados y partidos

**Pedido:** "Quiero cargar resultados y consultar los partidos de un equipo."

## Los 2 endpoints

| Endpoint | Para qué |
|---|---|
| `POST /partidos` | Cargar el resultado de un partido |
| `GET /equipos/{id}/partidos` | Ver los partidos de un equipo |

Forma de un partido:

```json
{ "id": 1, "fecha": 1, "local": "camba-cua", "visitante": "river", "golesLocal": 2, "golesVisitante": 1 }
```

Los datos se guardan en memoria.

- Dónde: los dos endpoints en `src/Liga.Api/Program.cs`.
- Ejemplo a seguir: `GET /equipos` y `tests/Liga.Api.Tests/EquiposTests.cs`.
- E2E: un test con `[Trait("Category", "E2E")]`. Una sola prueba: cargar un resultado y verlo al consultar el equipo.

El pedido está incompleto a propósito: descubrí qué falta decidir.

Probar a mano: `dotnet run --project src/Liga.Api` (puerto 5080)

## Implementación

- `POST /partidos` valida fecha, equipos existentes/distintos y goles (`>= 0`), genera el `id` incremental y devuelve `201 Created` (o `400 Bad Request` con `{ "error": "..." }`).
- `GET /equipos/{id}/partidos` devuelve los partidos del equipo ordenados por `fecha` e `id` (`200 OK`, o `404 Not Found` con `{ "error": "Equipo no encontrado" }`).
- Tests unitarios: `dotnet test --filter "Category!=E2E"` | E2E: `dotnet test --filter "Category=E2E"`.
