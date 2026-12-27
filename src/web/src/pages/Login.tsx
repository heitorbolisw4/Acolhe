import { useCallback, useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router'
import {
  CredenciaisInvalidasError,
  GoogleEmailComSenhaError,
  GoogleExpiradoError,
  GoogleSemContaError,
  login,
  loginGoogle,
  vincularGoogle,
} from '../api.ts'
import { salvarSessao } from '../auth.ts'
import BotaoGoogle from '../components/BotaoGoogle.tsx'
import CampoSenha from '../components/CampoSenha.tsx'
import { IconeAlerta } from '../components/Icones.tsx'
import LayoutAcesso from '../components/LayoutAcesso.tsx'

export default function Login() {
  const navigate = useNavigate()
  const [email, setEmail] = useState('')
  const [senha, setSenha] = useState('')
  const [erro, setErro] = useState<string | null>(null)
  const [enviando, setEnviando] = useState(false)
  // preenchida quando o e-mail do Google já tem conta com senha: o formulário passa a ligar as duas
  const [credencial, setCredencial] = useState<string | null>(null)

  const entrarComGoogle = useCallback(
    async (novaCredencial: string) => {
      setErro(null)
      setEnviando(true)
      try {
        salvarSessao(await loginGoogle(novaCredencial))
        navigate('/agenda', { replace: true })
      } catch (err) {
        if (err instanceof GoogleSemContaError) {
          navigate('/cadastro', { state: { google: err.conta } })
        } else if (err instanceof GoogleEmailComSenhaError) {
          setEmail(err.conta.email)
          setSenha('')
          setCredencial(novaCredencial)
        } else {
          setErro('Não foi possível entrar com o Google agora. Tente de novo.')
        }
      } finally {
        setEnviando(false)
      }
    },
    [navigate],
  )

  async function entrar(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    setErro(null)
    setEnviando(true)
    try {
      salvarSessao(await (credencial ? vincularGoogle(credencial, senha) : login(email, senha)))
      navigate('/agenda', { replace: true })
    } catch (err) {
      if (err instanceof GoogleExpiradoError) {
        setCredencial(null)
        setErro('O login do Google expirou. Clique no botão do Google de novo.')
        return
      }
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
        <p className="acesso-descricao">
          {credencial
            ? 'Este e-mail já tem uma conta. Confirme a senha para entrar com o Google daqui pra frente.'
            : 'Entre para acessar sua agenda clínica.'}
        </p>

        <label className="campo">
          <span>E-mail</span>
          <input
            type="email"
            autoComplete="email"
            required
            readOnly={credencial !== null}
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

        {credencial ? (
          <button type="button" className="botao acesso-voltar" onClick={() => setCredencial(null)}>
            Voltar
          </button>
        ) : (
          <BotaoGoogle aoReceberCredencial={entrarComGoogle} />
        )}

        <p className="acesso-rodape-form">
          Ainda não tem uma conta? <Link to="/cadastro">Cadastre-se</Link>
        </p>
      </form>
    </LayoutAcesso>
  )
}
