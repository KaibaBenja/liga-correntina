import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import type { Equipo, Partido } from '../types'
import { TarjetaPartido } from './TarjetaPartido'

const EQUIPOS: readonly Equipo[] = [
  { id: 'camba-cua', nombre: 'Camba Cuá FC' },
  { id: 'river', nombre: 'River Plate' },
]

describe('TarjetaPartido', () => {
  it('CA-1 muestra fecha, equipos, marcador y destaca al ganador', () => {
    const partido: Partido = {
      id: 1,
      fecha: 1,
      local: 'camba-cua',
      visitante: 'river',
      golesLocal: 2,
      golesVisitante: 1,
    }

    render(<TarjetaPartido partido={partido} equipos={EQUIPOS} />)

    expect(screen.getByRole('article')).toBeInTheDocument()
    expect(screen.getByText('Fecha 1')).toBeInTheDocument()
    expect(screen.getByText('2 - 1')).toBeInTheDocument()
    expect(screen.getByText('Ganó Camba Cuá FC')).toBeInTheDocument()
    const ganador = screen.getByText('Camba Cuá FC')
    expect(ganador.tagName).toBe('STRONG')
    expect(ganador).toHaveClass('ganador')
  })

  it('CA-2 muestra marcador y Empate sin destacar ganador cuando empatan', () => {
    const partido: Partido = {
      id: 2,
      fecha: 1,
      local: 'camba-cua',
      visitante: 'river',
      golesLocal: 1,
      golesVisitante: 1,
    }

    render(<TarjetaPartido partido={partido} equipos={EQUIPOS} />)

    expect(screen.getByText('1 - 1')).toBeInTheDocument()
    expect(screen.getByText('Empate')).toBeInTheDocument()
    expect(screen.getByText('Camba Cuá FC').tagName).not.toBe('STRONG')
    expect(screen.getByText('River Plate').tagName).not.toBe('STRONG')
  })

  it('CA-3 muestra vs y Sin jugar cuando los goles son null', () => {
    const partido: Partido = {
      id: 9,
      fecha: 3,
      local: 'camba-cua',
      visitante: 'river',
      golesLocal: null,
      golesVisitante: null,
    }

    render(<TarjetaPartido partido={partido} equipos={EQUIPOS} />)

    expect(screen.getByText('Fecha 3')).toBeInTheDocument()
    expect(screen.getByText('vs')).toBeInTheDocument()
    expect(screen.getByText('Sin jugar')).toBeInTheDocument()
    expect(screen.getByText('Camba Cuá FC').tagName).not.toBe('STRONG')
  })

  it('CA-4 usa el id como fallback cuando un equipo no esta en la lista', () => {
    const partido: Partido = {
      id: 10,
      fecha: 2,
      local: 'desconocido',
      visitante: 'river',
      golesLocal: 0,
      golesVisitante: 1,
    }

    render(<TarjetaPartido partido={partido} equipos={EQUIPOS} />)

    expect(screen.getByText('desconocido')).toBeInTheDocument()
    expect(screen.getByText('Ganó River Plate')).toBeInTheDocument()
  })
})
