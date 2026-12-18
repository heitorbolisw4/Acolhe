import { useEffect, useState, type FormEvent } from 'react'
import {
  cancelarConsulta,
  confirmarConsulta,
  DURACOES,
  listarPagamentos,
  realizarConsulta,
  remarcarConsulta,
  type Consulta,
  type Pagamento,
} from '../api.ts'
import { formatarDataCompleta, formatarHora, minutosEntre, valorData } from '../datas.ts'
import { lerReais } from '../dinheiro.ts'
import { ApiError } from '../http.ts'
import Campo from './Campo.tsx'
import { IconeAlerta, IconeCalendario, IconeCartao, IconeCheck, IconeRelogio } from './Icones.tsx'
import Modal from './Modal.tsx'

type Modo = 'acoes' | 'remarcar' | 'realizar'

// F11/F12/F13: card da consulta, com as ações permitidas em cada status.
export default function ModalDetalhesConsulta({
  consulta,
  hoje,
  aoFechar,
  aoAlterar,
  aoRegistrarPagamento,
}: {
  consulta: Consulta
  hoje: Date
  aoFechar: () => void
  aoAlterar: () => void
  aoRegistrarPagamento: (pagamento: Pagamento) => void
}) {
  const duracaoAtual = minutosEntre(consulta.inicio, consulta.fim)
  const [modo, setModo] = useState<Modo>('acoes')
  const [erro, setErro] = useState<string | null>(null)
  const [enviando, setEnviando] = useState(false)
  const [pagamento, setPagamento] = useState<Pagamento | null>(null)

  // remarcar
  const [data, setData] = useState(valorData(consulta.inicio))
  const [hora, setHora] = useState(formatarHora(consulta.inicio))
  const [duracaoMin, setDuracaoMin] = useState(duracaoAtual)
  const [erroHora, setErroHora] = useState<string | undefined>()

  // marcar como realizada
  const [valor, setValor] = useState('')
  const [erroValor, setErroValor] = useState<string | undefined>()

  const { status } = consulta
  const duracoes = DURACOES.includes(duracaoAtual) ? DURACOES : [...DURACOES, duracaoAtual].sort((a, b) => a - b)

  // RN05: o botão de pagamento só aparece enquanto o pagamento está em aberto
  useEffect(() => {
    if (status !== 'Realizada') return
    let ativo = true
    listarPagamentos()
      .then((lista) => ativo && setPagamento(lista.find((p) => p.consultaId === consulta.id) ?? null))
      .catch(() => ativo && setErro('Não foi possível carregar o pagamento desta consulta.'))
    return () => {
      ativo = false
    }
  }, [status, consulta.id])

  async function executar(acao: () => Promise<unknown>, padrao: string) {
    setErro(null)
    setEnviando(true)
    try {
      await acao()
      aoAlterar()
    } catch (err) {
      if (err instanceof ApiError && err.status === 409) setErroHora('Horário em conflito')
      else setErro(err instanceof ApiError && err.status !== 500 ? err.message : padrao)
    } finally {
      setEnviando(false)
    }
  }

  function remarcar(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    const inicio = new Date(`${data}T${hora}`)
    // RN01
    if (Number.isNaN(inicio.getTime()) || inicio <= new Date()) {
      setErroHora('A consulta não pode começar no passado.')
      return
    }
    executar(
      () => remarcarConsulta(consulta.id, inicio, duracaoMin),
      'Não foi possível remarcar a consulta. Tente de novo.',
    )
  }

  function realizar(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    const numero = lerReais(valor)
    if (numero === null) {
      setErroValor('Informe um valor maior que zero. Exemplo: 220,00.')
      return
    }
    executar(
      () => realizarConsulta(consulta.id, numero),
      'Não foi possível marcar a consulta como realizada. Tente de novo.',
    )
  }

  return (
    <Modal
      sobretitulo="Agenda"
      titulo="Detalhes da consulta"
      descricao="Confira os dados e gerencie o atendimento."
      aoFechar={aoFechar}
    >
      <div className="detalhes-resumo">
        <div className="detalhes-linha">
          <h3>{consulta.pacienteNome}</h3>
          <span className={`selo selo-${status.toLowerCase()}`}>{status}</span>
        </div>
        <p>
          <IconeCalendario width={16} height={16} /> {formatarDataCompleta(consulta.inicio)}
          <IconeRelogio width={16} height={16} /> {formatarHora(consulta.inicio)} · {duracaoAtual} min
        </p>
      </div>

      {consulta.obs && (
        <div className="detalhes-obs">
          <p className="sobretitulo">Observações</p>
          <p>{consulta.obs}</p>
        </div>
      )}

      {modo === 'remarcar' && (
        <form className="detalhes-form" onSubmit={remarcar}>
          <div className="campo-dupla">
            <Campo rotulo="Nova data">
              <input
                type="date"
                required
                min={valorData(hoje)}
                value={data}
                onChange={(e) => {
                  setData(e.target.value)
                  setErroHora(undefined)
                }}
              />
            </Campo>
            <Campo rotulo="Nova hora" erro={erroHora}>
              <input
                type="time"
                required
                value={hora}
                onChange={(e) => {
                  setHora(e.target.value)
                  setErroHora(undefined)
                }}
                aria-invalid={!!erroHora}
              />
            </Campo>
          </div>
          <Campo rotulo="Duração">
            <select value={duracaoMin} onChange={(e) => setDuracaoMin(Number(e.target.value))}>
              {duracoes.map((min) => (
                <option key={min} value={min}>
                  {min} minutos
                </option>
              ))}
            </select>
          </Campo>
          <div className="detalhes-acoes">
            <button type="button" className="botao" onClick={() => setModo('acoes')}>
              Voltar
            </button>
            <button type="submit" className="botao botao-cheio" disabled={enviando}>
              {enviando ? 'Salvando…' : 'Salvar novo horário'}
            </button>
          </div>
        </form>
      )}

      {modo === 'realizar' && (
        <form className="detalhes-form" onSubmit={realizar}>
          <Campo rotulo="Valor da consulta" erro={erroValor}>
            <input
              inputMode="decimal"
              placeholder="R$ 0,00"
              required
              value={valor}
              onChange={(e) => {
                setValor(e.target.value)
                setErroValor(undefined)
              }}
              aria-invalid={!!erroValor}
              autoFocus
            />
          </Campo>
          <div className="detalhes-acoes">
            <button type="button" className="botao" onClick={() => setModo('acoes')}>
              Voltar
            </button>
            <button type="submit" className="botao botao-cheio" disabled={enviando}>
              {enviando ? 'Salvando…' : 'Marcar como realizada'}
            </button>
          </div>
        </form>
      )}

      {erro && (
        <p className="alerta" role="alert">
          <IconeAlerta width={16} height={16} /> {erro}
        </p>
      )}

      {modo === 'acoes' && (
        <div className="detalhes-acoes">
          {status === 'Pendente' && (
            <button
              type="button"
              className="botao botao-cheio"
              disabled={enviando}
              onClick={() =>
                executar(
                  () => confirmarConsulta(consulta.id),
                  'Não foi possível confirmar a consulta. Tente de novo.',
                )
              }
            >
              <IconeCheck width={16} height={16} /> Confirmar
            </button>
          )}

          {/* RN04: só Confirmada pode virar Realizada */}
          {status === 'Confirmada' && (
            <button type="button" className="botao" onClick={() => setModo('realizar')}>
              Marcar como realizada
            </button>
          )}

          {(status === 'Pendente' || status === 'Confirmada') && (
            <button type="button" className="botao" onClick={() => setModo('remarcar')}>
              <IconeCalendario width={16} height={16} /> Remarcar
            </button>
          )}

          {pagamento?.status === 'EmAberto' && (
            <button type="button" className="botao" onClick={() => aoRegistrarPagamento(pagamento)}>
              <IconeCartao width={16} height={16} /> Registrar pagamento
            </button>
          )}

          {/* RN03: só Pendente ou Confirmada pode ser cancelada */}
          {(status === 'Pendente' || status === 'Confirmada') && (
            <button
              type="button"
              className="botao botao-perigo"
              disabled={enviando}
              onClick={() =>
                executar(
                  () => cancelarConsulta(consulta.id),
                  'Não foi possível cancelar a consulta. Tente de novo.',
                )
              }
            >
              Cancelar
            </button>
          )}
        </div>
      )}
    </Modal>
  )
}
