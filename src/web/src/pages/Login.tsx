import { useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router'
import { CredenciaisInvalidasError, login } from '../api.ts'
import { salvarSessao } from '../auth.ts'
import CampoSenha from '../components/CampoSenha.tsx'
import { IconeAlerta } from '../components/Icones.tsx'
import LayoutAcesso from '../components/LayoutAcesso.tsx'

export default function Login() {
  const navigate = useNavigate()
  const [email, setEmail] = useState('')
  const [senha, setSenha] = useState('')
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
    <LayoutAcesso>
      <form className="acesso-cartao" onSubmit={entrar}>
        <p className="sobretitulo">Acesso à sua conta</p>
        <h2>Boas-vindas ao Acolhe</h2>
        <p className="acesso-descricao">Entre para acessar sua agenda clínica.</p>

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
          <CampoSenha
            autoComplete="current-password"
            required
            value={senha}
            onChange={(e) => setSenha(e.target.value)}
            aria-invalid={erro !== null}
          />
        </label>

        {erro && (
          <p className="alerta" role="alert">
            <IconeAlerta width={16} height={16} /> {erro}
          </p>
        )}

        <button type="submit" className="botao-primario" disabled={enviando}>
          {enviando ? 'Entrando…' : 'Entrar'}
        </button>

        <p className="acesso-rodape-form">
          Ainda não tem uma conta? <Link to="/cadastro">Cadastre-se</Link>
        </p>
      </form>
    </LayoutAcesso>
  )
}
