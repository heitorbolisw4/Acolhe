import { useEffect, useState, type ReactNode } from 'react'
import { Link, useParams } from 'react-router'
import { obterPerfilPaciente, type ConsultaDoPaciente, type PerfilPaciente as Perfil } from '../api.ts'
import { IconeCalendario, IconeMensagem, IconeSetaEsquerda } from '../components/Icones.tsx'
import ModalPaciente from '../components/ModalPaciente.tsx'
import { formatarDiaLongo, formatarHora, minutosEntre } from '../datas.ts'
import { ApiError } from '../http.ts'
import { abrirLembreteWhatsApp } from '../lembrete.ts'
import { formatarTelefone } from '../telefone.ts'
import './PerfilPaciente.css'

const diaMesAno = new Intl.DateTimeFormat('pt-BR', { day: 'numeric', month: 'long', year: 'numeric' })

interface ItemProps {
  consulta: ConsultaDoPaciente
  // próximas mostram o dia da semana; o histórico mostra o ano
  data: (inicio: Date) => string
  children?: ReactNode
}

function ItemConsulta({ consulta: c, data, children }: ItemProps) {
  const detalhes = [formatarHora(c.inicio), `${minutosEntre(c.inicio, c.fim)} min`]
  if (c.obs) detalhes.push(c.obs)
  return (
    <li className="perfil-consulta">
      <span className="perfil-consulta-icone">
        <IconeCalendario width={18} height={18} />
      </span>
      <div className="perfil-consulta-texto">
        <strong>{data(c.inicio)}</strong>
        <span>{detalhes.join(' · ')}</span>
      </div>
      <span className={`selo selo-${c.status.toLowerCase()}`}>{c.status}</span>
      {children}
    </li>
  )
}

// F15: "Lembrar no WhatsApp" (RF15) em cada próxima consulta.
function BotaoLembrete({ consultaId }: { consultaId: number }) {
  const [abrindo, setAbrindo] = useState(false)
  const [falhou, setFalhou] = useState(false)

  async function lembrar() {
    setAbrindo(true)
    setFalhou(false)
    try {
      await abrirLembreteWhatsApp(consultaId)
    } catch {
      setFalhou(true)
    } finally {
      setAbrindo(false)
    }
  }

  return (
    <div className="perfil-lembrete">
      <button type="button" className="botao" onClick={lembrar} disabled={abrindo}>
        <IconeMensagem width={16} height={16} /> {abrindo ? 'Abrindo…' : 'Lembrar no WhatsApp'}
      </button>
      {falhou && (
        <p className="perfil-lembrete-erro" role="alert">
          Não foi possível gerar a mensagem.
        </p>
      )}
    </div>
  )
}

type Estado = { tipo: 'carregando' } | { tipo: 'erro'; mensagem: string } | { tipo: 'pronto'; perfil: Perfil }

// F06: card de perfil do paciente (RF07): dados, próximas consultas e histórico.
// F07: botão "Editar" (RF06). F15: lembrete por WhatsApp nas próximas consultas.
export default function PerfilPaciente() {
  const { id } = useParams()
  const [estado, setEstado] = useState<Estado>({ tipo: 'carregando' })
  const [editando, setEditando] = useState(false)
  // muda depois de editar, para buscar o perfil de novo sem recarregar a página
  const [versao, setVersao] = useState(0)

  useEffect(() => {
    let ativo = true
    obterPerfilPaciente(Number(id))
      .then((perfil) => ativo && setEstado({ tipo: 'pronto', perfil }))
      .catch((e) => {
        if (!ativo) return
        const naoEncontrado = e instanceof ApiError && (e.status === 404 || e.status === 400)
        setEstado({
          tipo: 'erro',
          mensagem: naoEncontrado ? 'Paciente não encontrado.' : 'Não foi possível carregar o paciente.',
        })
      })
    return () => {
      ativo = false
    }
  }, [id, versao])

  return (
    <main className="pagina">
      <Link to="/pacientes" className="perfil-voltar">
        <IconeSetaEsquerda width={14} height={14} /> Voltar para pacientes
      </Link>

      {estado.tipo === 'carregando' && <p className="vazio">Carregando…</p>}
      {estado.tipo === 'erro' && <p className="alerta">{estado.mensagem}</p>}

      {estado.tipo === 'pronto' && (
        <>
          <div className="pagina-cabecalho">
            <div>
              <p className="sobretitulo">Ficha do paciente</p>
              <h1>{estado.perfil.nome}</h1>
            </div>
          </div>

          <div className="perfil">
            <section className="cartao perfil-cartao">
              <div className="perfil-cartao-cabecalho">
                <h2>Dados do paciente</h2>
                <button type="button" className="botao" onClick={() => setEditando(true)}>
                  Editar
                </button>
              </div>
              <dl className="perfil-dados">
                <dt className="sobretitulo">Telefone</dt>
                <dd>{formatarTelefone(estado.perfil.telefone)}</dd>
                <dt className="sobretitulo">Observações</dt>
                <dd>{estado.perfil.obs || 'Nenhuma observação.'}</dd>
              </dl>
            </section>

            <div className="perfil-consultas">
              <section className="cartao perfil-cartao">
                <h2>Próximas consultas</h2>
                {estado.perfil.proximasConsultas.length === 0 ? (
                  <p className="perfil-vazio">Nenhuma consulta marcada.</p>
                ) : (
                  <ul>
                    {estado.perfil.proximasConsultas.map((c) => (
                      <ItemConsulta key={c.id} consulta={c} data={formatarDiaLongo}>
                        <BotaoLembrete consultaId={c.id} />
                      </ItemConsulta>
                    ))}
                  </ul>
                )}
              </section>

              <section className="cartao perfil-cartao">
                <h2>Histórico</h2>
                {estado.perfil.historico.length === 0 ? (
                  <p className="perfil-vazio">Nenhuma consulta no histórico.</p>
                ) : (
                  <ul>
                    {estado.perfil.historico.map((c) => (
                      <ItemConsulta key={c.id} consulta={c} data={(d) => diaMesAno.format(d)} />
                    ))}
                  </ul>
                )}
              </section>
            </div>
          </div>

          {editando && (
            <ModalPaciente
              paciente={estado.perfil}
              aoFechar={() => setEditando(false)}
              aoSalvar={() => {
                setEditando(false)
                setVersao((v) => v + 1)
              }}
            />
          )}
        </>
      )}
    </main>
  )
}
