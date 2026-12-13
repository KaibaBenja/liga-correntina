# Revisión: `react/specs/tarjeta-partido`

## 1. Historias de usuario

| ID | Estado | E2E que la prueba |
|---|---|---|
| HU-1 | Cumplida | `react/e2e/partidos.spec.ts` → `HU-1 muestra las tarjetas de partidos con marcador y ganador destacado` (verifica los 12 `<article>` de `partidos.json`, fecha, marcador, texto `Ganó Camba Cuá FC` y `<strong>` en el ganador). |

## 2. Criterios de aceptación

| ID | Estado | Test que lo prueba | Observaciones |
|---|---|---|---|
| CA-1 | Parcial en test (cumplido en código) | `react/src/components/TarjetaPartido.test.tsx` → `CA-1 muestra fecha, equipos, marcador y destaca al ganador` | El código cubre ganador local y visitante, pero el test CA-1 solo prueba ganador local y no aserta que el perdedor (`River Plate`) se muestre ni que carezca de `<strong>`. En CA-4 gana el visitante, pero tampoco se aserta `<strong>` ni clase `ganador` sobre él. |
| CA-2 | Cumplido | `react/src/components/TarjetaPartido.test.tsx` → `CA-2 muestra marcador y Empate sin destacar ganador cuando empatan` | Verifica marcador `1 - 1`, texto `Empate` y que ninguno de los dos equipos sea `STRONG`. |
| CA-3 | Cumplido | `react/src/components/TarjetaPartido.test.tsx` → `CA-3 muestra vs y Sin jugar cuando los goles son null` | Verifica `Fecha 3`, `vs`, `Sin jugar` y que el local no sea `STRONG` (no verifica explícitamente al visitante). |
| CA-4 | Cumplido | `react/src/components/TarjetaPartido.test.tsx` → `CA-4 usa el id como fallback cuando un equipo no esta en la lista` | Verifica el fallback `'desconocido'` y `Ganó River Plate`. |

## 3. Prueba humana (T3)

- **Marcada `[x]`** en `react/specs/tarjeta-partido/tasks.md` (línea 11).

## 4. Estado de `tasks.md`

- Todas las tareas (**T1** a **T5**) están marcadas `[x]` y coinciden con los artefactos presentes:
  - T1: tests unitarios `CA-1` a `CA-4` en `TarjetaPartido.test.tsx`.
  - T2: `TarjetaPartido.tsx` e integración en `App.tsx`.
  - T3: marcada `[x]`.
  - T4: E2E de `HU-1` en `e2e/partidos.spec.ts`.
  - T5: `react/README.md` actualizado con sección `## Implementación` y `spec.md` con `**Estado:** implementada`.

## 5. Cumplimiento de estándares (`general.md` y `react.md`)

### Conteo real de líneas y límites

| Archivo / Función | Líneas | Límite | Parámetros (máx. 3 / props máx. 4) | Anidamiento (máx. 2) | Estado |
|---|---:|---:|---:|---:|---|
| `TarjetaPartido.tsx` (archivo) | 68 | 150 | — | — | OK |
| `esPartidoJugado` | 3 | 20 | 1 | 0 | OK |
| `obtenerNombreEquipo` | 3 | 20 | 2 | 0 | OK |
| `obtenerGanador` | 7 | 20 | 1 | 1 | OK |
| `obtenerMarcador` | 4 | 20 | 1 | 1 | OK |
| `obtenerTextoEstado` | 6 | 20 | 3 | 1 | OK |
| `TarjetaPartido` (componente) | 23 | 80 (`react.md`) | 2 props | 0 | OK |
| `App.tsx` (archivo / `App`) | 19 / 14 | 150 / 80 | 0 props | 0 | OK |
| `TarjetaPartido.test.tsx` (archivo) | 84 | 200 | — | — | OK (cada `it` entre 15 y 20 líneas) |
| `e2e/partidos.spec.ts` (archivo) | 12 | 200 | — | — | OK |

### Reglas verificadas

- **Idioma y nombres (`general.md`, `react.md`)**: dominio en español, sin tildes ni `ñ` en identificadores ni archivos, booleanos con prefijo `es` (`esPartidoJugado`, `esGanadorLocal`, `esGanadorVisitante`), constantes en `UPPER_SNAKE_CASE`.
- **Arquitectura y React (`react.md`)**: *named exports* (`export function`), `interface TarjetaPartidoProps` con propiedades `readonly`, `import type`, sin `any`, lógica pura fuera del componente, HTML semántico (`<article>`, `<strong>`, `<section>`) con `aria-label`, sin estilos inline, `key={partido.id}`, sin `fetch` ni dependencias nuevas.
- **Tests (`general.md`, `react.md`)**: Vitest + Testing Library buscando por rol/texto (`getByRole`, `getByText`), estructura Arrange/Act/Assert sin lógica interna, un test por CA y un E2E por HU-1.
- **Observación menor (textos literales)**: en `TarjetaPartido.tsx` quedan dos separadores inline (`' - '` en línea 36 y `' contra '` en línea 56), mientras el resto de los textos sí están en constantes. No es bloqueante.

## 6. Casos borde sin test

1. **Empate `0 - 0`** (mencionado en `plan.md` como riesgo por `0` falsy): la implementación usa `!== null`, pero CA-2 solo prueba `1 - 1`.
2. **Goles parcialmente nulos** (`golesLocal: 2, golesVisitante: null` o viceversa, también listado en `plan.md`): el código devuelve `Sin jugar` / `vs`, sin test que lo cubra.
3. **Ganador visitante destacado**: no hay test unitario que verifique `<strong class="ganador">` cuando gana el equipo visitante (CA-1 solo prueba ganador local; CA-4 no aserta `<strong>` ni clase `ganador`).
4. **Equipo ganador ausente en `equipos` (o `equipos` vacío)**: CA-4 solo prueba el fallback cuando falta el equipo perdedor; no cubre `Ganó <id>` ni `<strong class="ganador"><id></strong>`.
5. **Verificación del perdedor en CA-1 y del visitante en CA-3**: CA-1 no valida que `River Plate` se renderice sin `<strong>`, y CA-3 solo verifica que el local no tenga `<strong>`.

## 7. Código que existe solo para que un test pase

- **Ninguno.** La implementación en `TarjetaPartido.tsx` y `App.tsx` es general y no contiene hardcodes ni ramas artificiales para satisfacer los tests.

## 8. Cambios fuera del alcance de la spec

- **Ninguno.** Todos los archivos revisados se ajustan al alcance de `spec.md` y `plan.md`, respetando lo declarado en "Fuera de alcance" (sin filtros, sin `fetch`, sin tabla de posiciones).
