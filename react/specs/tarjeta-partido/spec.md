# Tarjeta de resultado de un partido

**Módulo:** `react/`
**Estado:** implementada

## Problema
La aplicación solo muestra la lista de equipos y no permite ver los partidos en tarjetas ni distinguir visualmente quién ganó cada encuentro.

## Decisiones
- Mostrar el `nombre` completo de cada equipo buscando por `id` en `equipos` (si no existe, mostrar el `id` como fallback).
- Destacar al equipo ganador con `<strong>` y clase CSS `ganador`, y mostrar el texto `Ganó <Nombre>`.
- En empates (`golesLocal === golesVisitante`), no destacar ganador y mostrar `Empate`.
- En partidos sin jugar (`golesLocal === null` o `golesVisitante === null`), mostrar `vs` como marcador y `Sin jugar`, sin ganador.
- Cada tarjeta usa `<article>` semántico con `Fecha N`, local, marcador, visitante y estado del resultado.
- `App.tsx` muestra una sección `Partidos` con una `TarjetaPartido` por cada partido de `partidos.json` (`key={partido.id}`).

## Historias de usuario

| ID | Como | Quiero | Para |
|---|---|---|---|
| HU-1 | Espectador de la liga | ver cada partido en una tarjeta con su marcador y ganador destacado | identificar rápidamente el resultado de cada encuentro |

## Criterios de aceptación

| ID | Historia | Dado | Cuando | Entonces |
|---|---|---|---|---|
| CA-1 | HU-1 | un partido con ganador (local o visitante) | se renderiza `TarjetaPartido` | muestra `Fecha N`, nombres de ambos equipos, marcador `golesLocal - golesVisitante`, destaca al ganador (`<strong>` con clase `ganador`) y muestra `Ganó <Nombre>` |
| CA-2 | HU-1 | un partido empatado (`golesLocal === golesVisitante`) | se renderiza `TarjetaPartido` | muestra el marcador, no destaca ningún ganador y muestra `Empate` |
| CA-3 | HU-1 | un partido sin jugar (goles en `null`) | se renderiza `TarjetaPartido` | muestra `vs` como marcador, no destaca ganador y muestra `Sin jugar` |
| CA-4 | HU-1 | un partido con un `id` de equipo ausente en `equipos` | se renderiza `TarjetaPartido` | muestra el `id` como fallback sin errores |

## Fuera de alcance
- Filtros por fecha o por equipo.
- Carga de nuevos resultados desde el frontend o llamadas HTTP (`fetch`).
- Tabla de posiciones.
