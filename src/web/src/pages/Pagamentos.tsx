import { useEffect, useState } from 'react'
import { listarConsultas, listarPagamentos, type Consulta, type Pagamento } from '../api.ts'
import { IconeCalendario, IconeCartao } from '../components/Icones.tsx'
import ModalRegistrarPagamento from '../components/ModalRegistrarPagamento.tsx'
import { formatarDataCurta, inicioDoDia } from '../datas.ts'
import { formatarReais } from '../dinheiro.ts'
import './Pagamentos.css'

interface Linha {
  pagamento: Pagamento
  consulta: Consulta | undefined
}

// F14: consultas realizadas sem pagamento (RF14), com o botão do F13.
export default function Pagamentos() {
  const [hoje] = useState(() => inicioDoDia(new Date()))
  const [linhas, setLinhas] = useState<Linha[] | null>(null)
  const [erro, setErro] = useState(false)
  const [pagando, setPagando] = useState<Linha | null>(null)
  const [versao, setVersao] = useState(0)

  useEffect(() => {
    let ativo = true
    // a lista de pagamentos não traz paciente nem data: junta com as consultas
    Promise.all([listarPagamentos('EmAberto'), listarConsultas()])
      .then(([pagamentos, consultas]) => {
        if (!ativo) return
        const porId = new Map(consultas.map((c) => [c.id, c]))
        setLinhas(pagamentos.map((p) => ({ pagamento: p, consulta: porId.get(p.consultaId) })))
        setErro(false)
      })
      .catch(() => ativo && setErro(true))
    return () => {
      ativo = false
    }
  }, [versao])

  const total = linhas?.reduce((soma, l) => soma + l.pagamento.valor, 0) ?? 0
  const quantidade = linhas?.length ?? 0

  return (
    <main className="pagina">
      <div className="pagina-cabecalho">
        <div>
          <p className="sobretitulo">Controle financeiro</p>
          <h1>Pagamentos</h1>
          <p>Acompanhe os valores em aberto de consultas já realizadas.</p>
        </div>
      </div>

      <div className="pagamentos-resumo">
        <section className="cartao pagamentos-indicador">
          <p className="sobretitulo">
            Total em aberto <IconeCartao />
          </p>
          <strong>{formatarReais(total)}</strong>
          <span>Soma dos valores a receber</span>
        </section>
        <section className="cartao pagamentos-indicador">
          <p className="sobretitulo">
            Consultas não pagas <IconeCalendario />
          </p>
          <strong>{quantidade}</strong>
          <span>Atendimentos já realizados</span>
        </section>
      </div>

      <section className="cartao">
        <div className="pagamentos-titulo">
          <h2>Consultas realizadas não pagas</h2>
          <p>Registre o pagamento quando o valor for recebido.</p>
        </div>

        <table className="tabela">
          <thead>
            <tr>
              <th>Paciente</th>
              <th>Data da consulta</th>
              <th>Valor</th>
              <th>Status</th>
              <th>Ação</th>
            </tr>
          </thead>
          <tbody>
            {linhas?.map((linha) => (
              <tr key={linha.pagamento.id}>
                <td>{linha.consulta?.pacienteNome ?? '—'}</td>
                <td>{linha.consulta ? formatarDataCurta(linha.consulta.inicio) : '—'}</td>
                <td>{formatarReais(linha.pagamento.valor)}</td>
                <td>
                  <span className="selo selo-nao-pago">Não pago</span>
                </td>
                <td>
                  <button type="button" className="botao" onClick={() => setPagando(linha)}>
                    Registrar pagamento
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>

        {erro && <p className="vazio">Não foi possível carregar os pagamentos.</p>}
        {!erro && linhas?.length === 0 && <p className="vazio">Nenhuma consulta com pagamento em aberto.</p>}
      </section>

      {pagando && (
        <ModalRegistrarPagamento
          pagamento={pagando.pagamento}
          pacienteNome={pagando.consulta?.pacienteNome ?? ''}
          dataConsulta={pagando.consulta?.inicio ?? hoje}
          hoje={hoje}
          aoFechar={() => setPagando(null)}
          aoSalvar={() => {
            setPagando(null)
            setVersao((v) => v + 1)
          }}
        />
      )}
    </main>
  )
}
