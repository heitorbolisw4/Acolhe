import type { Consulta } from '../api.ts'
import { formatarDiaSemanaCurto, formatarHora, mesmoDia, minutosEntre } from '../datas.ts'
import './Calendario.css'

export const HORA_INICIAL = 8
export const HORA_FINAL = 22
const PX_POR_HORA = 60

// Abaixo dessas alturas o card fica em uma linha, ou sem texto.
const ALTURA_DUAS_LINHAS = 44
const ALTURA_COM_TEXTO = 16
// Altura mínima de uma consulta ativa, para continuar clicável.
const ALTURA_MINIMA_ATIVA = 22
// Espaço entre cards vizinhos.
const RESPIRO = 2

const HORAS_MARCADAS = Array.from(
  { length: HORA_FINAL - HORA_INICIAL },
  (_, i) => HORA_INICIAL + i,
)

// Um retângulo desenhado na coluna do dia, em minutos desde a meia-noite.
interface Bloco {
  consulta: Consulta
  inicio: number
  fim: number
  chave: string
}

const minutosDoDia = (data: Date) => data.getHours() * 60 + data.getMinutes()

function intervalo(c: Consulta): [number, number] {
  const inicio = minutosDoDia(c.inicio)
  return [inicio, inicio + minutosEntre(c.inicio, c.fim)]
}

// Tira de [inicio, fim) os trechos ocupados (ordenados) e devolve o que sobra.
function subtrair(inicio: number, fim: number, ocupados: [number, number][]): [number, number][] {
  const sobra: [number, number][] = []
  let cursor = inicio
  for (const [ocupadoInicio, ocupadoFim] of ocupados) {
    if (ocupadoFim <= cursor || ocupadoInicio >= fim) continue
    if (ocupadoInicio > cursor) sobra.push([cursor, ocupadoInicio])
    cursor = Math.max(cursor, ocupadoFim)
  }
  if (cursor < fim) sobra.push([cursor, fim])
  return sobra
}

// As consultas ativas aparecem inteiras. A cancelada só aparece nos trechos
// que nenhuma ativa ocupa, para o cinza não ficar por baixo de um horário novo.
function blocosDoDia(consultas: Consulta[]): Bloco[] {
  const ativas = consultas.filter((c) => c.status !== 'Cancelada')
  const ocupados = ativas.map(intervalo).sort((a, b) => a[0] - b[0])

  // Entre canceladas no mesmo horário, vale a mais recente: ela ocupa o espaço
  // e as mais antigas só aparecem no que sobra. Como a API não informa quando
  // a consulta foi cancelada, a mais recente é a de maior id.
  const canceladas: Bloco[] = []
  const tomados = [...ocupados]
  for (const c of consultas.filter((x) => x.status === 'Cancelada').sort((x, y) => y.id - x.id)) {
    const trechos = subtrair(...intervalo(c), tomados)
    trechos.forEach(([inicio, fim], n) => canceladas.push({ consulta: c, inicio, fim, chave: `${c.id}-${n}` }))
    tomados.push(...trechos)
    tomados.sort((x, y) => x[0] - y[0])
  }

  const blocosAtivos = ativas.map((c): Bloco => {
    const [inicio, fim] = intervalo(c)
    return { consulta: c, inicio, fim, chave: String(c.id) }
  })

  // canceladas primeiro: as ativas ficam por cima
  return [...canceladas, ...blocosAtivos]
}

interface Props {
  hoje: Date
  dias: Date[]
  consultas: Consulta[]
  aoSelecionar: (consulta: Consulta) => void
}

// F08/F09: grade de horários com as consultas na posição e cor do status.
export default function Calendario({ hoje, dias, consultas, aoSelecionar }: Props) {
  const alturaTotal = (HORA_FINAL - HORA_INICIAL) * PX_POR_HORA

  function posicao(bloco: Bloco) {
    const cancelada = bloco.consulta.status === 'Cancelada'
    const topo = ((bloco.inicio - HORA_INICIAL * 60) / 60) * PX_POR_HORA
    const alturaReal = ((bloco.fim - bloco.inicio) / 60) * PX_POR_HORA - RESPIRO * 2
    const altura = cancelada ? Math.max(alturaReal, 0) : Math.max(alturaReal, ALTURA_MINIMA_ATIVA)
    // consultas fora da grade ficam presas na borda, para não sumirem
    const topoLimitado = Math.min(Math.max(topo, 0), alturaTotal - altura - RESPIRO * 2)
    return { top: topoLimitado + RESPIRO, height: altura }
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
          style={{ height: alturaTotal, backgroundSize: `100% ${PX_POR_HORA}px` }}
        >
          {blocosDoDia(consultas.filter((c) => mesmoDia(c.inicio, dia))).map((bloco) => {
            const { consulta: c } = bloco
            const estilo = posicao(bloco)
            if (estilo.height <= 0) return null

            const formato =
              estilo.height < ALTURA_COM_TEXTO
                ? ' sem-texto'
                : estilo.height < ALTURA_DUAS_LINHAS
                  ? ' compacta'
                  : ''

            return (
              <button
                key={bloco.chave}
                type="button"
                className={`calendario-consulta status-${c.status.toLowerCase()}${formato}`}
                style={estilo}
                onClick={() => aoSelecionar(c)}
                title={`${formatarHora(c.inicio)} · ${c.pacienteNome ?? ''} · ${c.status}`}
              >
                <span>{formatarHora(c.inicio)}</span>
                <strong>{c.pacienteNome}</strong>
              </button>
            )
          })}
        </div>
      ))}
    </div>
  )
}
