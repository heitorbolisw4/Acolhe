import { useEffect, useState } from 'react'
import { listarConsultas, listarPacientes, type Consulta } from '../api.ts'
import { formatarDiaLongo, formatarDiaNumerico, formatarHora, minutosEntre, somarDias } from '../datas.ts'
import { IconeMensagem, IconeSino } from './Icones.tsx'

// RF15: mensagem padrão e link do WhatsApp Web.
function linkWhatsApp(consulta: Consulta, telefone: string): string {
  const mensagem = `Olá, ${consulta.pacienteNome}! Sua consulta é amanhã, ${formatarDiaNumerico(consulta.inicio)}, às ${formatarHora(consulta.inicio)}.`
  return `https://wa.me/55${telefone}?text=${encodeURIComponent(mensagem)}`
}

// F16: consultas de amanhã, cada uma com o botão "Lembrar no WhatsApp" (F15).
export default function LembretesAmanha({ hoje, versao }: { hoje: Date; versao: number }) {
  const amanha = somarDias(hoje, 1)
  const chaveDia = amanha.getTime()
  const [consultas, setConsultas] = useState<Consulta[] | null>(null)
  const [telefones, setTelefones] = useState<Map<number, string>>(new Map())
  const [erro, setErro] = useState(false)

  useEffect(() => {
    let ativo = true
    const dia = new Date(chaveDia)
    Promise.all([listarConsultas(dia, new Date(somarDias(dia, 1).getTime() - 1)), listarPacientes()])
      .then(([lista, pacientes]) => {
        if (!ativo) return
        // a API devolve da mais recente para a mais antiga; os lembretes seguem a ordem do dia
        setConsultas(
          lista
            .filter((c) => c.status !== 'Cancelada')
            .sort((a, b) => a.inicio.getTime() - b.inicio.getTime()),
        )
        setTelefones(new Map(pacientes.map((p) => [p.id, p.telefone])))
        setErro(false)
      })
      .catch(() => ativo && setErro(true))
    return () => {
      ativo = false
    }
  }, [chaveDia, versao])

  return (
    <aside className="cartao lembretes">
      <h2>
        <IconeSino /> Lembretes de amanhã
      </h2>
      <p className="lembretes-dia">{formatarDiaLongo(amanha)}</p>

      {erro && <p className="lembretes-vazio">Não foi possível carregar os lembretes.</p>}
      {consultas?.length === 0 && <p className="lembretes-vazio">Nenhuma consulta amanhã.</p>}

      {consultas?.map((c) => {
        const telefone = telefones.get(c.pacienteId)
        return (
          <div key={c.id} className="lembrete">
            <div className="detalhes-linha">
              <strong>{c.pacienteNome}</strong>
              <span className={`selo selo-${c.status.toLowerCase()}`}>{c.status}</span>
            </div>
            <p>
              {formatarHora(c.inicio)} · {minutosEntre(c.inicio, c.fim)} min
            </p>
            {telefone && (
              <a
                className="botao"
                href={linkWhatsApp(c, telefone)}
                target="_blank"
                rel="noreferrer"
              >
                <IconeMensagem width={16} height={16} /> Lembrar no WhatsApp
              </a>
            )}
          </div>
        )
      })}
    </aside>
  )
}
