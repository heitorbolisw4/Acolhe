import { useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router'
import { CredenciaisInvalidasError, login } from '../api.ts'
import { salvarSessao } from '../auth.ts'
import { IconeAlerta, IconeCalendario, IconeOlho, IconeOlhoFechado } from '../components/Icones.tsx'
import Logo from '../components/Logo.tsx'
import './Login.css'

export default function Login() {
  const navigate = useNavigate()
  const [email, setEmail] = useState('')
  const [senha, setSenha] = useState('')
  const [mostrarSenha, setMostrarSenha] = useState(false)
  const [erro, setErro] = useState<string | null>(null)
  const [enviando, setEnviando] = useState(false)

  async function entrar(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    setErro(null)
    setEnviando(true)
    try {
      salvarSessao(await login(email, senha))
      navigate('/agenda', { replace: true })
    } catch (err) {
      setErro(
        err instanceof CredenciaisInvalidasError
          ? 'E-mail ou senha inválidos'
          : 'Não foi possível entrar agora. Tente de novo.',
      )
    } finally {
      setEnviando(false)
    }
  }

  return (
    <div className="login">
      <aside className="login-marca">
        <Logo />

        <div className="login-chamada">
          <p className="sobretitulo">Agenda para psicólogos</p>
          <h1>
            Mais tempo
            <br />
            para acolher.
          </h1>
          <p className="login-subtitulo">
            Organize consultas, pacientes e pagamentos em um só lugar.
          </p>
        </div>

        <div className="login-exemplo" aria-hidden="true">
          <p className="sobretitulo">
            <IconeCalendario width={15} height={15} /> Quinta-feira · 10:00
          </p>
          <div className="login-exemplo-linha">
            <strong>Consulta de acompanhamento</strong>
            <span className="selo">Confirmada</span>
          </div>
        </div>

        <p className="sobretitulo login-rodape">Acolhe / Gestão da prática clínica</p>
      </aside>

      <main className="login-area">
        <form className="login-cartao" onSubmit={entrar}>
          <p className="sobretitulo">Acesso à sua conta</p>
          <h2>Boas-vindas ao Acolhe</h2>
          <p className="login-descricao">Entre para acessar sua agenda clínica.</p>

          <label className="campo">
            <span>E-mail</span>
            <input
              type="email"
              autoComplete="email"
              required
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              aria-invalid={erro !== null}
            />
          </label>

          <label className="campo">
            <span>Senha</span>
            <span className="campo-senha">
              <input
                type={mostrarSenha ? 'text' : 'password'}
                autoComplete="current-password"
                required
                value={senha}
                onChange={(e) => setSenha(e.target.value)}
                aria-invalid={erro !== null}
              />
              <button
                type="button"
                className="campo-senha-botao"
                onClick={() => setMostrarSenha((v) => !v)}
                aria-label={mostrarSenha ? 'Ocultar senha' : 'Mostrar senha'}
              >
                {mostrarSenha ? <IconeOlhoFechado /> : <IconeOlho />}
              </button>
            </span>
          </label>

          {erro && (
            <p className="alerta" role="alert">
              <IconeAlerta width={16} height={16} /> {erro}
            </p>
          )}

          <button type="submit" className="botao-primario" disabled={enviando}>
            {enviando ? 'Entrando…' : 'Entrar'}
          </button>

          <p className="login-cadastro">
            Ainda não tem uma conta? <Link to="/cadastro">Cadastre-se</Link>
          </p>
        </form>
      </main>
    </div>
  )
}
