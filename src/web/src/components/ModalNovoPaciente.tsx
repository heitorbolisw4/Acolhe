import { useState, type FormEvent } from 'react'
import { criarPaciente, type NovoPaciente } from '../api.ts'
import { ApiError } from '../http.ts'
import { digitosTelefone } from '../telefone.ts'
import Campo from './Campo.tsx'
import { IconeAlerta } from './Icones.tsx'
import Modal from './Modal.tsx'

type Erros = Partial<Record<keyof NovoPaciente, string>>

const ERRO_TELEFONE = 'Informe o DDD. Exemplo: (11) 98765-4321.'

// F04: formulário "Novo paciente" (RF04).
export default function ModalNovoPaciente({
  aoFechar,
  aoSalvar,
}: {
  aoFechar: () => void
  aoSalvar: () => void
}) {
  const [dados, setDados] = useState<NovoPaciente>({ nome: '', telefone: '', obs: '' })
  const [erros, setErros] = useState<Erros>({})
  const [erroGeral, setErroGeral] = useState<string | null>(null)
  const [enviando, setEnviando] = useState(false)

  function alterar(campo: keyof NovoPaciente, valor: string) {
    setDados((d) => ({ ...d, [campo]: valor }))
    setErros((e) => ({ ...e, [campo]: undefined }))
  }

  async function salvar(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    setErroGeral(null)

    const telefone = digitosTelefone(dados.telefone)
    if (!telefone) {
      setErros({ telefone: ERRO_TELEFONE })
      return
    }

    setEnviando(true)
    try {
      await criarPaciente({ ...dados, telefone })
      aoSalvar()
    } catch (err) {
      // as regras do domínio voltam como 400 com a mensagem do campo
      const mensagem = err instanceof ApiError && err.status === 400 ? err.message : null
      if (mensagem && /telefone/i.test(mensagem)) setErros({ telefone: mensagem })
      else if (mensagem && /nome/i.test(mensagem)) setErros({ nome: mensagem })
      else if (mensagem && /observa/i.test(mensagem)) setErros({ obs: mensagem })
      else setErroGeral(mensagem ?? 'Não foi possível salvar o paciente. Tente de novo.')
    } finally {
      setEnviando(false)
    }
  }

  return (
    <Modal
      sobretitulo="Pacientes"
      titulo="Novo paciente"
      descricao="Cadastre os dados de contato para usar na agenda."
      aoFechar={aoFechar}
    >
      <form onSubmit={salvar}>
        <Campo rotulo="Nome completo" erro={erros.nome}>
          <input
            required
            maxLength={50}
            value={dados.nome}
            onChange={(e) => alterar('nome', e.target.value)}
            aria-invalid={!!erros.nome}
            autoFocus
          />
        </Campo>

        <Campo rotulo="Telefone com DDD" erro={erros.telefone}>
          <input
            type="tel"
            required
            value={dados.telefone}
            onChange={(e) => alterar('telefone', e.target.value)}
            aria-invalid={!!erros.telefone}
          />
        </Campo>

        <Campo rotulo="Observações" erro={erros.obs}>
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
            {enviando ? 'Salvando…' : 'Salvar paciente'}
          </button>
        </div>
      </form>
    </Modal>
  )
}
