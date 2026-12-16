import { useState, type FormEvent } from 'react'
import { cancelarConsulta, DURACOES, remarcarConsulta, type Consulta } from '../api.ts'
import { formatarDataCompleta, formatarHora, minutosEntre, valorData } from '../datas.ts'
import { ApiError } from '../http.ts'
import Campo from './Campo.tsx'
import { IconeAlerta, IconeCalendario, IconeRelogio } from './Icones.tsx'
import Modal from './Modal.tsx'

// F11/F12: card da consulta. A API tem cancelar e remarcar; Confirmar e
// Marcar como realizada entram quando os endpoints existirem.
export default function ModalDetalhesConsulta({
  consulta,
  hoje,
  aoFechar,
  aoAlterar,
}: {
  consulta: Consulta
  hoje: Date
  aoFechar: () => void
  aoAlterar: () => void
}) {
  const duracaoAtual = minutosEntre(consulta.inicio, consulta.fim)
  const [erro, setErro] = useState<string | null>(null)
  const [enviando, setEnviando] = useState(false)
  const [remarcando, setRemarcando] = useState(false)
  const [data, setData] = useState(valorData(consulta.inicio))
  const [hora, setHora] = useState(formatarHora(consulta.inicio))
  const [duracaoMin, setDuracaoMin] = useState(duracaoAtual)
  const [erroHora, setErroHora] = useState<string | undefined>()

  // RN03: só Pendente ou Confirmada pode ser cancelada (e remarcada)
  const emAberto = consulta.status === 'Pendente' || consulta.status === 'Confirmada'
  const duracoes = DURACOES.includes(duracaoAtual) ? DURACOES : [...DURACOES, duracaoAtual].sort((a, b) => a - b)

  function mensagem(err: unknown, padrao: string) {
    return err instanceof ApiError && err.status !== 500 ? err.message : padrao
  }

  async function cancelar() {
    setErro(null)
    setEnviando(true)
    try {
      await cancelarConsulta(consulta.id)
      aoAlterar()
    } catch (err) {
      setErro(mensagem(err, 'Não foi possível cancelar a consulta. Tente de novo.'))
    } finally {
      setEnviando(false)
    }
  }

  async function remarcar(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    setErro(null)

    const inicio = new Date(`${data}T${hora}`)
    // RN01
    if (Number.isNaN(inicio.getTime()) || inicio <= new Date()) {
      setErroHora('A consulta não pode começar no passado.')
      return
    }

    setEnviando(true)
    try {
      await remarcarConsulta(consulta.id, inicio, duracaoMin)
      aoAlterar()
    } catch (err) {
      if (err instanceof ApiError && err.status === 409) setErroHora('Horário em conflito')
      else setErro(mensagem(err, 'Não foi possível remarcar a consulta. Tente de novo.'))
    } finally {
      setEnviando(false)
    }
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
          <span className={`selo selo-${consulta.status.toLowerCase()}`}>{consulta.status}</span>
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

      {remarcando && (
        <form className="detalhes-remarcar" onSubmit={remarcar}>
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
            <button type="button" className="botao" onClick={() => setRemarcando(false)}>
              Voltar
            </button>
            <button type="submit" className="botao botao-cheio" disabled={enviando}>
              {enviando ? 'Salvando…' : 'Salvar novo horário'}
            </button>
          </div>
        </form>
      )}

      {erro && (
        <p className="alerta" role="alert">
          <IconeAlerta width={16} height={16} /> {erro}
        </p>
      )}

      {emAberto && !remarcando && (
        <div className="detalhes-acoes">
          <button type="button" className="botao" onClick={() => setRemarcando(true)}>
            <IconeCalendario width={16} height={16} /> Remarcar
          </button>
          <button type="button" className="botao botao-perigo" onClick={cancelar} disabled={enviando}>
            {enviando ? 'Cancelando…' : 'Cancelar'}
          </button>
        </div>
      )}
    </Modal>
  )
}
