import type { Equipo, Partido } from '../types'

type Ganador = 'local' | 'visitante' | null

export interface TarjetaPartidoProps {
  readonly partido: Partido
  readonly equipos: readonly Equipo[]
}

const CLASE_TARJETA = 'tarjeta-partido'
const CLASE_GANADOR = 'ganador'
const TEXTO_EMPATE = 'Empate'
const TEXTO_SIN_JUGAR = 'Sin jugar'
const MARCADOR_SIN_JUGAR = 'vs'
const PREFIJO_GANO = 'Ganó '
const PREFIJO_FECHA = 'Fecha '

function esPartidoJugado(partido: Partido): boolean {
  return partido.golesLocal !== null && partido.golesVisitante !== null
}

function obtenerNombreEquipo(id: string, equipos: readonly Equipo[]): string {
  return equipos.find((equipo) => equipo.id === id)?.nombre ?? id
}

function obtenerGanador(partido: Partido): Ganador {
  const { golesLocal, golesVisitante } = partido
  if (golesLocal === null || golesVisitante === null) return null
  if (golesLocal > golesVisitante) return 'local'
  if (golesVisitante > golesLocal) return 'visitante'
  return null
}

function obtenerMarcador(partido: Partido): string {
  if (!esPartidoJugado(partido)) return MARCADOR_SIN_JUGAR
  return `${partido.golesLocal} - ${partido.golesVisitante}`
}

function obtenerTextoEstado(partido: Partido, ganador: Ganador, equipos: readonly Equipo[]): string {
  if (!esPartidoJugado(partido)) return TEXTO_SIN_JUGAR
  if (ganador === 'local') return `${PREFIJO_GANO}${obtenerNombreEquipo(partido.local, equipos)}`
  if (ganador === 'visitante') return `${PREFIJO_GANO}${obtenerNombreEquipo(partido.visitante, equipos)}`
  return TEXTO_EMPATE
}

export function TarjetaPartido({ partido, equipos }: TarjetaPartidoProps) {
  const nombreLocal = obtenerNombreEquipo(partido.local, equipos)
  const nombreVisitante = obtenerNombreEquipo(partido.visitante, equipos)
  const ganador = obtenerGanador(partido)
  const marcador = obtenerMarcador(partido)
  const estado = obtenerTextoEstado(partido, ganador, equipos)
  const esGanadorLocal = ganador === 'local'
  const esGanadorVisitante = ganador === 'visitante'

  return (
    <article className={CLASE_TARJETA} aria-label={`${nombreLocal} contra ${nombreVisitante}`}>
      <p>{`${PREFIJO_FECHA}${partido.fecha}`}</p>
      <p>
        {esGanadorLocal ? <strong className={CLASE_GANADOR}>{nombreLocal}</strong> : <span>{nombreLocal}</span>}
        {' '}
        <span>{marcador}</span>
        {' '}
        {esGanadorVisitante ? <strong className={CLASE_GANADOR}>{nombreVisitante}</strong> : <span>{nombreVisitante}</span>}
      </p>
      <p>{estado}</p>
    </article>
  )
}
