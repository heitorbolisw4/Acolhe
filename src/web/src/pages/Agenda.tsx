import { useEffect, useState } from 'react'
import { listarConsultas, type Consulta, type Pagamento } from '../api.ts'
import Calendario from '../components/Calendario.tsx'
import { IconeMais, IconeSetaDireita, IconeSetaEsquerda } from '../components/Icones.tsx'
import LembretesAmanha from '../components/LembretesAmanha.tsx'
import ModalDetalhesConsulta from '../components/ModalDetalhesConsulta.tsx'
import ModalNovaConsulta from '../components/ModalNovaConsulta.tsx'
import ModalRegistrarPagamento from '../components/ModalRegistrarPagamento.tsx'
import {
  formatarDataCompleta,
  formatarIntervalo,
  inicioDaSemana,
  inicioDoDia,
  mesmoDia,
  somarDias,
} from '../datas.ts'
import './Agenda.css'

type Visao = 'dia' | 'semana'

// F08/F09: agenda em calendário, por semana ou por dia (RF10).
export default function Agenda() {
  const [visao, setVisao] = useState<Visao>('semana')
  // fixado na montagem da tela: o render não pode depender do relógio
  const [hoje] = useState(() => inicioDoDia(new Date()))
  const [referencia, setReferencia] = useState(hoje)
  const [consultas, setConsultas] = useState<Consulta[]>([])
  const [erro, setErro] = useState(false)
  const [selecionada, setSelecionada] = useState<Consulta | null>(null)
  const [novaAberta, setNovaAberta] = useState(false)
  const [pagando, setPagando] = useState<{ pagamento: Pagamento; consulta: Consulta } | null>(null)
  const [versao, setVersao] = useState(0)

  const inicio = visao === 'semana' ? inicioDaSemana(referencia) : referencia
  const totalDias = visao === 'semana' ? 7 : 1
  const fim = somarDias(inicio, totalDias)
  const chaveInicio = inicio.getTime()
  const chaveFim = fim.getTime()

  useEffect(() => {
    let ativo = true
    listarConsultas(new Date(chaveInicio), new Date(chaveFim - 1))
      .then((lista) => {
        if (!ativo) return
        setConsultas(lista)
        setErro(false)
      })
      .catch(() => ativo && setErro(true))
    return () => {
      ativo = false
    }
  }, [chaveInicio, chaveFim, versao])

  // Semana: segunda a sexta, e sábado/domingo só quando têm consulta.
  const dias = Array.from({ length: totalDias }, (_, i) => somarDias(inicio, i)).filter(
    (dia) =>
      visao === 'dia' ||
      (dia.getDay() !== 0 && dia.getDay() !== 6) ||
      consultas.some((c) => mesmoDia(c.inicio, dia)),
  )

  const titulo =
    visao === 'semana'
      ? formatarIntervalo(dias[0], dias[dias.length - 1])
      : formatarDataCompleta(referencia)

  function navegar(sentido: 1 | -1) {
    setReferencia((r) => somarDias(r, sentido * (visao === 'semana' ? 7 : 1)))
  }

  function atualizar() {
    setSelecionada(null)
    setNovaAberta(false)
    setPagando(null)
    setVersao((v) => v + 1)
  }

  return (
    <main className="pagina">
      <div className="pagina-cabecalho">
        <div>
          <p className="sobretitulo">Rotina clínica</p>
          <h1>Agenda</h1>
          <p>Visualize suas consultas e organize os próximos atendimentos.</p>
        </div>
        <button type="button" className="botao botao-cheio" onClick={() => setNovaAberta(true)}>
          <IconeMais width={16} height={16} /> Nova consulta
        </button>
      </div>

      <div className="agenda">
        <section className="cartao agenda-calendario">
          <div className="agenda-barra">
            <button type="button" className="botao botao-icone" onClick={() => navegar(-1)} aria-label="Anterior">
              <IconeSetaEsquerda width={16} height={16} />
            </button>
            <button type="button" className="botao botao-icone" onClick={() => navegar(1)} aria-label="Próximo">
              <IconeSetaDireita width={16} height={16} />
            </button>
            <h2>{titulo}</h2>

            <button type="button" className="botao" onClick={() => setReferencia(hoje)}>
              Hoje
            </button>
            <div className="agenda-visao" role="group" aria-label="Visão">
              {(['dia', 'semana'] as const).map((v) => (
                <button
                  key={v}
                  type="button"
                  className={visao === v ? 'ativo' : ''}
                  aria-pressed={visao === v}
                  onClick={() => setVisao(v)}
                >
                  {v === 'dia' ? 'Dia' : 'Semana'}
                </button>
              ))}
            </div>
          </div>

          {erro && <p className="alerta agenda-erro">Não foi possível carregar as consultas.</p>}

          <Calendario hoje={hoje} dias={dias} consultas={consultas} aoSelecionar={setSelecionada} />

          <ul className="agenda-legenda">
            {['Confirmada', 'Pendente', 'Cancelada', 'Realizada'].map((s) => (
              <li key={s}>
                <span className={`status-${s.toLowerCase()}`} /> {s}
              </li>
            ))}
          </ul>
        </section>

        <LembretesAmanha hoje={hoje} versao={versao} />
      </div>

      {novaAberta && (
        <ModalNovaConsulta
          hoje={hoje}
          dataInicial={referencia < hoje ? hoje : referencia}
          aoFechar={() => setNovaAberta(false)}
          aoSalvar={atualizar}
        />
      )}

      {selecionada && (
        <ModalDetalhesConsulta
          consulta={selecionada}
          hoje={hoje}
          aoFechar={() => setSelecionada(null)}
          aoAlterar={atualizar}
          aoRegistrarPagamento={(pagamento) => {
            setPagando({ pagamento, consulta: selecionada })
            setSelecionada(null)
          }}
        />
      )}

      {pagando && (
        <ModalRegistrarPagamento
          pagamento={pagando.pagamento}
          pacienteNome={pagando.consulta.pacienteNome ?? ''}
          dataConsulta={pagando.consulta.inicio}
          hoje={hoje}
          aoFechar={() => setPagando(null)}
          aoSalvar={atualizar}
        />
      )}
    </main>
  )
}
