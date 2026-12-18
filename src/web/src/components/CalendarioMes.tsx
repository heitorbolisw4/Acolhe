import type { Consulta } from '../api.ts'
import { formatarDiaSemanaCurto, formatarHora, mesmoDia } from '../datas.ts'
import './Calendario.css'
import './CalendarioMes.css'

// Quantas consultas cabem na célula do dia; o resto vira "+N".
const POR_DIA = 3

interface Props {
  hoje: Date
  mes: Date
  dias: Date[]
  consultas: Consulta[]
  aoSelecionar: (consulta: Consulta) => void
  aoAbrirDia: (dia: Date) => void
}

// Visão do mês: uma célula por dia, com as consultas em uma linha cada.
export default function CalendarioMes({ hoje, mes, dias, consultas, aoSelecionar, aoAbrirDia }: Props) {
  return (
    <div className="calendario-mes">
      {dias.slice(0, 7).map((dia) => (
        <div key={`cab-${dia.getDay()}`} className="calendario-mes-semana">
          {formatarDiaSemanaCurto(dia)}
        </div>
      ))}

      {dias.map((dia) => {
        // ativas antes das canceladas, cada grupo por horário
        const doDia = consultas
          .filter((c) => mesmoDia(c.inicio, dia))
          .sort(
            (a, b) =>
              Number(a.status === 'Cancelada') - Number(b.status === 'Cancelada') ||
              a.inicio.getTime() - b.inicio.getTime(),
          )
        const visiveis = doDia.slice(0, POR_DIA)
        const restantes = doDia.length - visiveis.length

        const classes = ['calendario-mes-dia']
        if (dia.getMonth() !== mes.getMonth()) classes.push('fora')
        if (mesmoDia(dia, hoje)) classes.push('hoje')

        return (
          <div key={dia.toISOString()} className={classes.join(' ')}>
            <button
              type="button"
              className="calendario-mes-numero"
              onClick={() => aoAbrirDia(dia)}
              aria-label={`Abrir o dia ${dia.getDate()}`}
            >
              {dia.getDate()}
            </button>
            {visiveis.map((c) => (
              <button
                key={c.id}
                type="button"
                className={`calendario-mes-consulta status-${c.status.toLowerCase()}`}
                onClick={() => aoSelecionar(c)}
                title={`${formatarHora(c.inicio)} · ${c.pacienteNome ?? ''} · ${c.status}`}
              >
                <span>{formatarHora(c.inicio)}</span> {c.pacienteNome}
              </button>
            ))}
            {restantes > 0 && (
              <button type="button" className="calendario-mes-mais" onClick={() => aoAbrirDia(dia)}>
                +{restantes} {restantes === 1 ? 'consulta' : 'consultas'}
              </button>
            )}
          </div>
        )
      })}
    </div>
  )
}
