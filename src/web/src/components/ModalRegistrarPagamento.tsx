import { useState, type FormEvent } from 'react'
import {
  FORMAS_PAGAMENTO,
  ROTULO_FORMA_PAGAMENTO,
  quitarPagamento,
  type FormaPagamento,
  type Pagamento,
} from '../api.ts'
import { formatarDataCurta, valorData } from '../datas.ts'
import { formatarReais } from '../dinheiro.ts'
import { ApiError } from '../http.ts'
import Campo from './Campo.tsx'
import { IconeAlerta } from './Icones.tsx'
import Modal from './Modal.tsx'

// F13: registrar o pagamento de uma consulta realizada (RF13). O valor vem do
// pagamento que a API criou ao marcar a consulta como realizada.
export default function ModalRegistrarPagamento({
  pagamento,
  pacienteNome,
  dataConsulta,
  hoje,
  aoFechar,
  aoSalvar,
}: {
  pagamento: Pagamento
  pacienteNome: string
  dataConsulta: Date
  hoje: Date
  aoFechar: () => void
  aoSalvar: () => void
}) {
  const [data, setData] = useState(valorData(hoje))
  const [forma, setForma] = useState<FormaPagamento>('Pix')
  const [erroData, setErroData] = useState<string | undefined>()
  const [erro, setErro] = useState<string | null>(null)
  const [enviando, setEnviando] = useState(false)

  async function registrar(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    setErro(null)

    // RN06: pagamento não pode ter data no futuro
    if (!data || data > valorData(hoje)) {
      setErroData('A data do pagamento não pode ser no futuro.')
      return
    }

    setEnviando(true)
    try {
      await quitarPagamento(pagamento.id, new Date(`${data}T00:00`), forma)
      aoSalvar()
    } catch (err) {
      setErro(
        err instanceof ApiError && err.status !== 500
          ? err.message
          : 'Não foi possível registrar o pagamento. Tente de novo.',
      )
    } finally {
      setEnviando(false)
    }
  }

  return (
    <Modal
      sobretitulo="Pagamentos"
      titulo="Registrar pagamento"
      descricao={`${pacienteNome} · Consulta de ${formatarDataCurta(dataConsulta)}`}
      aoFechar={aoFechar}
    >
      <form onSubmit={registrar}>
        <div className="campo-dupla">
          <Campo rotulo="Valor">
            <input value={formatarReais(pagamento.valor)} readOnly />
          </Campo>
          <Campo rotulo="Data do pagamento" erro={erroData}>
            <input
              type="date"
              required
              max={valorData(hoje)}
              value={data}
              onChange={(e) => {
                setData(e.target.value)
                setErroData(undefined)
              }}
              aria-invalid={!!erroData}
            />
          </Campo>
        </div>

        <Campo rotulo="Forma de pagamento">
          <select value={forma} onChange={(e) => setForma(e.target.value as FormaPagamento)}>
            {FORMAS_PAGAMENTO.map((f) => (
              <option key={f} value={f}>
                {ROTULO_FORMA_PAGAMENTO[f]}
              </option>
            ))}
          </select>
        </Campo>

        {erro && (
          <p className="alerta" role="alert">
            <IconeAlerta width={16} height={16} /> {erro}
          </p>
        )}

        <div className="modal-acoes">
          <button type="button" className="botao" onClick={aoFechar}>
            Cancelar
          </button>
          <button type="submit" className="botao botao-cheio" disabled={enviando}>
            {enviando ? 'Registrando…' : 'Registrar pagamento'}
          </button>
        </div>
      </form>
    </Modal>
  )
}
