import { useEffect, useState } from 'react'
import { listarConsultas, obterLinkLembrete, type Consulta } from '../api.ts'
import { formatarDiaLongo, formatarHora, minutosEntre, somarDias } from '../datas.ts'
import { IconeMensagem, IconeSino } from './Icones.tsx'

// F16: consultas de amanhã, cada uma com o botão "Lembrar no WhatsApp" (F15).
export default function LembretesAmanha({ hoje, versao }: { hoje: Date; versao: number }) {
  const amanha = somarDias(hoje, 1)
  const chaveDia = amanha.getTime()
  const [consultas, setConsultas] = useState<Consulta[] | null>(null)
  const [erro, setErro] = useState(false)
  const [abrindo, setAbrindo] = useState<number | null>(null)
  const [falhou, setFalhou] = useState<number | null>(null)

  useEffect(() => {
    let ativo = true
    const dia = new Date(chaveDia)
    listarConsultas(dia, new Date(somarDias(dia, 1).getTime() - 1))
      .then((lista) => {
        if (!ativo) return
        // a API devolve da mais recente para a mais antiga; os lembretes seguem a ordem do dia
        setConsultas(
          lista
            .filter((c) => c.status !== 'Cancelada')
            .sort((a, b) => a.inicio.getTime() - b.inicio.getTime()),
        )
        setErro(false)
      })
      .catch(() => ativo && setErro(true))
    return () => {
      ativo = false
    }
  }, [chaveDia, versao])

  // RF15: a mensagem vem pronta da API. A aba abre já no clique, para o
  // navegador não bloquear o pop-up, e recebe o link quando a API responde.
  async function lembrar(consulta: Consulta) {
    const aba = window.open('', '_blank')
    setAbrindo(consulta.id)
    setFalhou(null)
    try {
      const url = await obterLinkLembrete(consulta.id)
      if (aba) {
        aba.opener = null
        aba.location.href = url
      } else {
        window.open(url, '_blank', 'noopener')
      }
    } catch {
      aba?.close()
      setFalhou(consulta.id)
    } finally {
      setAbrindo(null)
    }
  }

  return (
    <aside className="cartao lembretes">
      <h2>
        <IconeSino /> Lembretes de amanhã
      </h2>
      <p className="lembretes-dia">{formatarDiaLongo(amanha)}</p>

      {erro && <p className="lembretes-vazio">Não foi possível carregar os lembretes.</p>}
      {consultas?.length === 0 && <p className="lembretes-vazio">Nenhuma consulta amanhã.</p>}

      {consultas?.map((c) => (
        <div key={c.id} className="lembrete">
          <div className="detalhes-linha">
            <strong>{c.pacienteNome}</strong>
            <span className={`selo selo-${c.status.toLowerCase()}`}>{c.status}</span>
          </div>
          <p>
            {formatarHora(c.inicio)} · {minutosEntre(c.inicio, c.fim)} min
          </p>
          <button
            type="button"
            className="botao"
            onClick={() => lembrar(c)}
            disabled={abrindo === c.id}
          >
            <IconeMensagem width={16} height={16} />{' '}
            {abrindo === c.id ? 'Abrindo…' : 'Lembrar no WhatsApp'}
          </button>
          {falhou === c.id && (
            <p className="lembrete-erro" role="alert">
              Não foi possível gerar a mensagem.
            </p>
          )}
        </div>
      ))}
    </aside>
  )
}
