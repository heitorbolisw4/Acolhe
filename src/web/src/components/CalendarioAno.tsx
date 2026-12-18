import type { Consulta } from '../api.ts'
import { formatarMes, inicioDaSemana, mesmoDia, somarDias, valorData } from '../datas.ts'
import './CalendarioAno.css'

const INICIAIS = ['S', 'T', 'Q', 'Q', 'S', 'S', 'D']

interface Props {
  hoje: Date
  ano: number
  consultas: Consulta[]
  aoAbrirDia: (dia: Date) => void
  aoAbrirMes: (mes: Date) => void
}

// Visão do ano: os 12 meses em miniatura. Dias com consulta ativa ficam
// marcados, mais escuros quanto mais consultas tiverem.
export default function CalendarioAno({ hoje, ano, consultas, aoAbrirDia, aoAbrirMes }: Props) {
  const porDia = new Map<string, number>()
  for (const c of consultas) {
    if (c.status === 'Cancelada') continue
    const chave = valorData(c.inicio)
    porDia.set(chave, (porDia.get(chave) ?? 0) + 1)
  }

  return (
    <div className="calendario-ano">
      {Array.from({ length: 12 }, (_, m) => {
        const primeiro = new Date(ano, m, 1)
        const inicioGrade = inicioDaSemana(primeiro)
        const ultimo = new Date(ano, m + 1, 0)
        const diasNaGrade = Math.round((ultimo.getTime() - inicioGrade.getTime()) / 86400000) + 1
        const semanas = Math.ceil(diasNaGrade / 7)
        const dias = Array.from({ length: semanas * 7 }, (_, i) => somarDias(inicioGrade, i))
        const totalMes = dias
          .filter((d) => d.getMonth() === m)
          .reduce((soma, d) => soma + (porDia.get(valorData(d)) ?? 0), 0)

        return (
          <section key={m} className="calendario-ano-mes">
            <button type="button" className="calendario-ano-titulo" onClick={() => aoAbrirMes(primeiro)}>
              {formatarMes(primeiro)}
              {totalMes > 0 && <span>{totalMes}</span>}
            </button>
            <div className="calendario-ano-grade">
              {INICIAIS.map((letra, i) => (
                <span key={i} className="calendario-ano-inicial">
                  {letra}
                </span>
              ))}
              {dias.map((dia) => {
                if (dia.getMonth() !== m) return <span key={dia.toISOString()} />
                const total = porDia.get(valorData(dia)) ?? 0
                const classes = ['calendario-ano-dia']
                if (total > 0) classes.push(total >= 3 ? 'muitas' : 'com-consulta')
                if (mesmoDia(dia, hoje)) classes.push('hoje')
                return (
                  <button
                    key={dia.toISOString()}
                    type="button"
                    className={classes.join(' ')}
                    onClick={() => aoAbrirDia(dia)}
                    title={total > 0 ? `${total} ${total === 1 ? 'consulta' : 'consultas'}` : undefined}
                  >
                    {dia.getDate()}
                  </button>
                )
              })}
            </div>
          </section>
        )
      })}
    </div>
  )
}
