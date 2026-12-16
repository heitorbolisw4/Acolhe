import type { ReactNode } from 'react'
import { IconeCalendario } from './Icones.tsx'
import Logo from './Logo.tsx'
import './LayoutAcesso.css'

// Painel da marca à esquerda e o formulário à direita (telas 01 e 02).
export default function LayoutAcesso({ children }: { children: ReactNode }) {
  return (
    <div className="acesso">
      <aside className="acesso-marca">
        <Logo />

        <div className="acesso-chamada">
          <p className="sobretitulo">Agenda para psicólogos</p>
          <h1>
            Mais tempo
            <br />
            para acolher.
          </h1>
          <p className="acesso-subtitulo">
            Organize consultas, pacientes e pagamentos em um só lugar.
          </p>
        </div>

        <div className="acesso-exemplo" aria-hidden="true">
          <p className="sobretitulo">
            <IconeCalendario width={15} height={15} /> Quinta-feira · 10:00
          </p>
          <div className="acesso-exemplo-linha">
            <strong>Consulta de acompanhamento</strong>
            <span className="selo">Confirmada</span>
          </div>
        </div>

        <p className="sobretitulo acesso-rodape">Acolhe / Gestão da prática clínica</p>
      </aside>

      <main className="acesso-area">{children}</main>
    </div>
  )
}
