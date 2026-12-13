# Plan: Tarjeta de resultado de un partido

**Módulo:** `react/`
**Spec:** `spec.md`

## Archivo de código
Ruta del único archivo de código que se toca (según el estándar del módulo):

- `react/src/components/TarjetaPartido.tsx` (más integración en `react/src/App.tsx`).
- Tests unitarios: `react/src/components/TarjetaPartido.test.tsx`.
- Test E2E: `react/e2e/partidos.spec.ts`.

## Enfoque
- Definir `interface TarjetaPartidoProps` con propiedades `readonly` (`partido` y `equipos`).
- Extraer funciones puras fuera del componente para resolver nombre de equipo, determinar ganador (`'local' | 'visitante' | null`), formatear marcador (`2 - 1` o `vs`) y texto de estado (`Ganó <Nombre>`, `Empate`, `Sin jugar`), usando constantes `UPPER_SNAKE_CASE`.
- Renderizar `<article>` semántico con `aria-label`, `Fecha N`, nombres (ganador en `<strong className="ganador">`), marcador y estado, sin estilos inline.
- En `App.tsx`, importar `partidos.json` y renderizar una sección `<section aria-label="Partidos">` con `<h2>Partidos</h2>` y `TarjetaPartido` por cada partido.

## Estándares que aplican
- `general.md`: dominio en español, sin tildes/ñ en identificadores, funciones <= 20 líneas y <= 3 parámetros, anidamiento <= 2, archivo <= 150 líneas, sin textos mágicos, un test por CA y un E2E para HU-1.
- `react.md`: *named exports* (`export function`), `interface TarjetaPartidoProps` con `readonly`, `import type`, sin `any`, HTML semántico y accesibilidad, sin estilos inline, componente <= 80 líneas, props <= 4, tests buscando por rol/texto (`getByRole`, `getByText`).

## Riesgos y casos borde
- Partido con goles `0 - 0`: `0` es falsy en JS; comprobar explícitamente `=== null` en lugar de `!golesLocal`.
- Goles parcialmente nulos (uno `null` y otro número): tratarlo como `Sin jugar` si cualquiera de los dos es `null`.
