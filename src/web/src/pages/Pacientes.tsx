import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { listarPacientes, type PacienteResumo } from '../api.ts'
import { IconeBusca, IconeMais } from '../components/Icones.tsx'
import ModalNovoPaciente from '../components/ModalNovoPaciente.tsx'
import { formatarTelefone } from '../telefone.ts'
import './Pacientes.css'

// F05: lista de pacientes com busca por nome (RF05).
export default function Pacientes() {
  const [busca, setBusca] = useState('')
  const [pacientes, setPacientes] = useState<PacienteResumo[] | null>(null)
  const [erro, setErro] = useState(false)
  const [novoAberto, setNovoAberto] = useState(false)
  const [versao, setVersao] = useState(0)

  useEffect(() => {
    let ativo = true
    // espera a pessoa parar de digitar antes de buscar
    const espera = setTimeout(() => {
      listarPacientes(busca)
        .then((lista) => {
          if (!ativo) return
          setPacientes(lista)
          setErro(false)
        })
        .catch(() => ativo && setErro(true))
    }, 250)
    return () => {
      ativo = false
      clearTimeout(espera)
    }
  }, [busca, versao])

  const total = pacientes?.length ?? 0
  const contagem = busca.trim()
    ? `${total} ${total === 1 ? 'paciente encontrado' : 'pacientes encontrados'}`
    : `${total} ${total === 1 ? 'paciente cadastrado' : 'pacientes cadastrados'}`

  return (
    <main className="pagina">
      <div className="pagina-cabecalho">
        <div>
          <p className="sobretitulo">Cadastros</p>
          <h1>Pacientes</h1>
          <p>Encontre fichas e acompanhe as consultas de cada paciente.</p>
        </div>
        <button type="button" className="botao botao-cheio" onClick={() => setNovoAberto(true)}>
          <IconeMais width={16} height={16} /> Novo paciente
        </button>
      </div>

      <section className="cartao">
        <div className="pacientes-barra">
          <label className="pacientes-busca">
            <IconeBusca width={17} height={17} />
            <input
              type="search"
              placeholder="Buscar por nome"
              value={busca}
              onChange={(e) => setBusca(e.target.value)}
              aria-label="Buscar por nome"
            />
          </label>
          {pacientes && <span className="pacientes-contagem">{contagem}</span>}
        </div>

        <table className="tabela pacientes-tabela">
          <thead>
            <tr>
              <th>Nome</th>
              <th>Telefone</th>
            </tr>
          </thead>
          <tbody>
            {pacientes?.map((p) => (
              <tr key={p.id}>
                <td>
                  <Link to={`/pacientes/${p.id}`} className="pacientes-nome">
                    {p.nome}
                  </Link>
                </td>
                <td>{formatarTelefone(p.telefone)}</td>
              </tr>
            ))}
          </tbody>
        </table>

        {erro && <p className="vazio">Não foi possível carregar os pacientes.</p>}
        {!erro && pacientes?.length === 0 && (
          <p className="vazio">
            {busca.trim() ? 'Nenhum paciente com esse nome.' : 'Nenhum paciente cadastrado ainda.'}
          </p>
        )}
      </section>

      {novoAberto && (
        <ModalNovoPaciente
          aoFechar={() => setNovoAberto(false)}
          aoSalvar={() => {
            setNovoAberto(false)
            setVersao((v) => v + 1)
          }}
        />
      )}
    </main>
  )
}
