import { NavLink, Outlet, useLocation, useNavigate } from 'react-router'
import { encerrarSessao } from '../auth.ts'
import { IconeCalendario, IconeCartao, IconePacientes, IconeSair, IconeSetaDireita } from './Icones.tsx'
import Logo from './Logo.tsx'
import './LayoutApp.css'

const MENU = [
  { para: '/agenda', rotulo: 'Agenda', Icone: IconeCalendario },
  { para: '/pacientes', rotulo: 'Pacientes', Icone: IconePacientes },
  { para: '/pagamentos', rotulo: 'Pagamentos', Icone: IconeCartao },
]

// F03: menu lateral (Agenda, Pacientes, Pagamentos, Sair) e o topo com a trilha.
export default function LayoutApp() {
  const navigate = useNavigate()
  const { pathname } = useLocation()
  const atual = MENU.find((item) => pathname.startsWith(item.para))

  function sair() {
    encerrarSessao()
    navigate('/login', { replace: true })
  }

  return (
    <div className="app">
      <aside className="app-menu">
        <Logo />

        <nav>
          <p className="sobretitulo app-menu-titulo">Espaço clínico</p>
          {MENU.map(({ para, rotulo, Icone }) => (
            <NavLink key={para} to={para} className="app-menu-item">
              <Icone /> {rotulo}
            </NavLink>
          ))}
        </nav>

        <button type="button" className="app-menu-item app-sair" onClick={sair}>
          <IconeSair /> Sair
        </button>
      </aside>

      <div className="app-conteudo">
        <header className="app-topo">
          <span>Área clínica</span>
          <IconeSetaDireita width={14} height={14} />
          <strong>{atual?.rotulo}</strong>
        </header>
        <Outlet />
      </div>
    </div>
  )
}
