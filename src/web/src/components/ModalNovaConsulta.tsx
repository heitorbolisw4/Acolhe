import { useEffect, useState, type FormEvent } from 'react'
import { criarConsulta, DURACOES, listarPacientes, type PacienteResumo } from '../api.ts'
import { valorData } from '../datas.ts'
import { ApiError } from '../http.ts'
import Campo from './Campo.tsx'
import { IconeAlerta } from './Icones.tsx'
import Modal from './Modal.tsx'


interface Dados {
  pacienteId: string
  data: string
  hora: string
  duracaoMin: number
  obs: string
}

type Erros = Partial<Record<keyof Dados, string>>

// F10: formulário "Nova consulta" (RF08). Conflito de horário (RF09) volta 409 da API.
export default function ModalNovaConsulta({
  hoje,
  dataInicial,
  aoFechar,
  aoSalvar,
}: {
  hoje: Date
  dataInicial: Date
  aoFechar: () => void
  aoSalvar: () => void
}) {
  const [pacientes, setPacientes] = useState<PacienteResumo[]>([])
  const [dados, setDados] = useState<Dados>({
    pacienteId: '',
    data: valorData(dataInicial),
    hora: '',
    duracaoMin: 50,
    obs: '',
  })
  const [erros, setErros] = useState<Erros>({})
  const [erroGeral, setErroGeral] = useState<string | null>(null)
  const [enviando, setEnviando] = useState(false)

  useEffect(() => {
    listarPacientes()
      .then(setPacientes)
      .catch(() => setErroGeral('Não foi possível carregar os pacientes.'))
  }, [])

  function alterar<K extends keyof Dados>(campo: K, valor: Dados[K]) {
    setDados((d) => ({ ...d, [campo]: valor }))
    setErros((e) => ({ ...e, [campo]: undefined, ...(campo === 'data' ? { hora: undefined } : {}) }))
  }

  async function salvar(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    setErroGeral(null)

    const inicio = new Date(`${dados.data}T${dados.hora}`)
    if (Number.isNaN(inicio.getTime())) {
      setErros({ hora: 'Informe a data e a hora.' })
      return
    }
    // RN01
    if (inicio <= new Date()) {
      setErros({ hora: 'A consulta não pode começar no passado.' })
      return
    }

    setEnviando(true)
    try {
      await criarConsulta({
        inicio,
        duracaoMin: dados.duracaoMin,
        obs: dados.obs,
        pacienteId: Number(dados.pacienteId),
      })
      aoSalvar()
    } catch (err) {
      if (err instanceof ApiError && err.status === 409) setErros({ hora: 'Horário em conflito' })
      else if (err instanceof ApiError && err.status === 400) setErroGeral(err.message)
      else setErroGeral('Não foi possível salvar a consulta. Tente de novo.')
    } finally {
      setEnviando(false)
    }
  }

  return (
    <Modal
      sobretitulo="Agenda"
      titulo="Nova consulta"
      descricao="Preencha os dados para reservar um horário na agenda."
      aoFechar={aoFechar}
    >
      <form onSubmit={salvar}>
        <Campo rotulo="Paciente" erro={erros.pacienteId}>
          <select
            required
            value={dados.pacienteId}
            onChange={(e) => alterar('pacienteId', e.target.value)}
          >
            <option value="" disabled>
              Selecione o paciente
            </option>
            {pacientes.map((p) => (
              <option key={p.id} value={p.id}>
                {p.nome}
              </option>
            ))}
          </select>
        </Campo>

        <div className="campo-dupla">
          <Campo rotulo="Data" erro={erros.data}>
            <input
              type="date"
              required
              min={valorData(hoje)}
              value={dados.data}
              onChange={(e) => alterar('data', e.target.value)}
            />
          </Campo>
          <Campo rotulo="Hora" erro={erros.hora}>
            <input
              type="time"
              required
              value={dados.hora}
              onChange={(e) => alterar('hora', e.target.value)}
              aria-invalid={!!erros.hora}
            />
          </Campo>
        </div>

        <Campo rotulo="Duração">
          <select
            value={dados.duracaoMin}
            onChange={(e) => alterar('duracaoMin', Number(e.target.value))}
          >
            {DURACOES.map((min) => (
              <option key={min} value={min}>
                {min} minutos
              </option>
            ))}
          </select>
        </Campo>

        <Campo rotulo="Observações">
          <textarea
            maxLength={500}
            placeholder="Adicionar observações (opcional)"
            value={dados.obs}
            onChange={(e) => alterar('obs', e.target.value)}
          />
        </Campo>

        {erroGeral && (
          <p className="alerta" role="alert">
            <IconeAlerta width={16} height={16} /> {erroGeral}
          </p>
        )}

        <div className="modal-acoes">
          <button type="button" className="botao" onClick={aoFechar}>
            Cancelar
          </button>
          <button type="submit" className="botao botao-cheio" disabled={enviando}>
            {enviando ? 'Salvando…' : 'Salvar consulta'}
          </button>
        </div>
      </form>
    </Modal>
  )
}
