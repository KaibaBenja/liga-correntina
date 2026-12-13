# Estándares: react/

Stack: React, TypeScript, Vite, Vitest. Además de [general.md](general.md).

## Nombres

| Qué | Formato | Ejemplo |
|---|---|---|
| Componente (archivo) | `PascalCase.tsx` | `ListaEquipos.tsx` |
| Test de componente | `<Componente>.test.tsx`, al lado | `ListaEquipos.test.tsx` |
| Hook | `useCamelCase.ts` | `useEquipos.ts` |
| Utilidad / datos | `camelCase.ts` | `tabla.ts` |
| Tipos | `PascalCase`, en `types.ts` | `Equipo` |
| Variables y funciones | `camelCase` | `equiposFiltrados` |
| Constantes | `UPPER_SNAKE_CASE` | `MAX_EQUIPOS` |
| Props | `camelCase`; handlers `onAlgo` | `onSeleccionar` |
| E2E | `e2e/<tema>.spec.ts` | `inicio.spec.ts` |

## Arquitectura

```
src/
  components/   un componente por archivo, con su test al lado
  hooks/        lógica con estado reutilizable
  data/         JSON de ejemplo
  types.ts      tipos compartidos
  App.tsx       arma la pantalla
```

- Solo componentes funcionales con *named exports* (`export function MiComponente`). Sin clases ni `export default` en componentes.
- El componente recibe datos por props; no hace `fetch` directo (eso va en un hook).
- Lógica pura (cálculos) fuera del componente, en funciones testeables.
- Usar HTML semántico y accesibilidad básica (`<article>`, `<time>`, `aria-label` cuando corresponda).
- Evitar estilos inline (`style={{ ... }}`); usar clases CSS.
- Sin estado global ni librerías nuevas.

## Límites propios

- Componente: máximo 80 líneas de JSX + lógica.
- Props: máximo 4. Más → agrupar en un objeto tipado.

## TypeScript

- `strict` activo. Prohibido `any`; usar `unknown` y estrechar.
- Tipar las props con `interface <Componente>Props` y propiedades `readonly`.
- `import type` para tipos.
- Listas con `key` estable (`id`, nunca el índice).

## Tests

- Vitest + Testing Library. Se busca por rol/label (`getByRole`), no por clase CSS.
- E2E con Playwright en `e2e/`.
- Comandos: `npm test`, `npm run e2e`.
