# React: tarjeta de resultado

**Pedido:** "Quiero ver cada partido en una tarjeta, y que se note quién ganó."

- Datos: `src/data/partidos.json` y `src/data/equipos.json`.
- Dónde: un componente nuevo `src/components/TarjetaPartido.tsx`, mostrado en `src/App.tsx`.
- Ejemplo a seguir: `src/components/ListaEquipos.tsx` y su test.
- E2E: en `e2e/`.

El pedido está incompleto a propósito: descubrí qué falta decidir.

Probar a mano: `npm run dev`

## Implementación

- `TarjetaPartido` muestra cada partido en un `<article>` con fecha, nombres completos (fallback al `id`), marcador (`golesLocal - golesVisitante` o `vs`), ganador destacado en `<strong>` con clase `ganador`, y estado (`Ganó <Nombre>`, `Empate` o `Sin jugar`).
- `App.tsx` renderiza todas las tarjetas de `partidos.json` en la sección `Partidos`.
- Tests unitarios: `npm test` | E2E: `npm run e2e`.
