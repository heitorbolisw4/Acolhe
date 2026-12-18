import type { Consulta } from '../api.ts'
import { formatarDiaSemanaCurto, formatarHora, mesmoDia } from '../datas.ts'
import './Calendario.css'

export const HORA_INICIAL = 8
export const HORA_FINAL = 22
const PX_POR_HORA = 60

const HORAS_MARCADAS = Array.from(
  { length: (HORA_FINAL - HORA_INICIAL) / 2 },
  (_, i) => HORA_INICIAL + i * 2,
)

interface Props {
  hoje: Date
  dias: Date[]
  consultas: Consulta[]
  aoSelecionar: (consulta: Consulta) => void
}

// F08/F09: grade de horários com as consultas na posição e cor do status.
export default function Calendario({ hoje, dias, consultas, aoSelecionar }: Props) {
  const alturaTotal = (HORA_FINAL - HORA_INICIAL) * PX_POR_HORA

  function posicao(consulta: Consulta) {
    const minutosDoDia = consulta.inicio.getHours() * 60 + consulta.inicio.getMinutes()
    const duracao = (consulta.fim.getTime() - consulta.inicio.getTime()) / 60000
    const topo = ((minutosDoDia - HORA_INICIAL * 60) / 60) * PX_POR_HORA
    const altura = Math.max((duracao / 60) * PX_POR_HORA, 30)
    // consultas fora da grade ficam presas na borda, para não sumirem
    const topoLimitado = Math.min(Math.max(topo, 0), alturaTotal - altura)
    return { top: topoLimitado + 3, height: altura - 6 }
  }

  return (
    <div className="calendario" style={{ gridTemplateColumns: `54px repeat(${dias.length}, 1fr)` }}>
      <div className="calendario-fuso">BRT</div>
      {dias.map((dia) => {
        const ehHoje = mesmoDia(dia, hoje)
        return (
          <div key={dia.toISOString()} className={ehHoje ? 'calendario-dia hoje' : 'calendario-dia'}>
            <span>{formatarDiaSemanaCurto(dia)}</span>
            <strong>{dia.getDate()}</strong>
          </div>
        )
      })}

      <div className="calendario-horas" style={{ height: alturaTotal }}>
        {HORAS_MARCADAS.map((h) => (
          <span key={h} style={{ top: (h - HORA_INICIAL) * PX_POR_HORA }}>
            {String(h).padStart(2, '0')}:00
          </span>
        ))}
      </div>

      {dias.map((dia) => (
        <div
          key={dia.toISOString()}
          className={mesmoDia(dia, hoje) ? 'calendario-coluna hoje' : 'calendario-coluna'}
          style={{ height: alturaTotal, backgroundSize: `100% ${PX_POR_HORA * 2}px` }}
        >
          {consultas
            .filter((c) => mesmoDia(c.inicio, dia))
            // canceladas primeiro: as ativas (novas ou remarcadas) ficam por cima
            .sort((a, b) => Number(b.status === 'Cancelada') - Number(a.status === 'Cancelada'))
            .map((c) => (
              <button
                key={c.id}
                type="button"
                className={`calendario-consulta status-${c.status.toLowerCase()}`}
                style={posicao(c)}
                onClick={() => aoSelecionar(c)}
                title={`${formatarHora(c.inicio)} · ${c.pacienteNome ?? ''} · ${c.status}`}
              >
                <span>{formatarHora(c.inicio)}</span>
                <strong>{c.pacienteNome}</strong>
              </button>
            ))}
        </div>
      ))}
    </div>
  )
}
