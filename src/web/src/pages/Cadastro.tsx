import { useState, type FormEvent } from 'react'
import { Link, useLocation, useNavigate } from 'react-router'
import {
  CadastroInvalidoError,
  GoogleExpiradoError,
  registrar,
  registrarGoogle,
  type CampoCadastro,
  type ContaGoogle,
  type DadosCadastro,
} from '../api.ts'
import { salvarSessao } from '../auth.ts'
import Campo from '../components/Campo.tsx'
import CampoSenha from '../components/CampoSenha.tsx'
import { IconeAlerta } from '../components/Icones.tsx'
import LayoutAcesso from '../components/LayoutAcesso.tsx'
import { crpValido } from '../crp.ts'

type Erros = Partial<Record<CampoCadastro, string>>

const ERRO_CRP = 'Informe um CRP válido. Exemplo: 06/12345.'

export default function Cadastro() {
  const navigate = useNavigate()
  // vem do login quando a conta Google ainda não tem cadastro: falta só o CRP
  const google = (useLocation().state as { google?: ContaGoogle } | null)?.google
  const [dados, setDados] = useState<DadosCadastro>({
    nome: google?.nome ?? '',
    crp: '',
    email: google?.email ?? '',
    senha: '',
  })
  const [erros, setErros] = useState<Erros>({})
  const [erroGeral, setErroGeral] = useState<string | null>(null)
  const [enviando, setEnviando] = useState(false)

  function alterar(campo: CampoCadastro, valor: string) {
    setDados((d) => ({ ...d, [campo]: valor }))
    setErros((e) => ({ ...e, [campo]: undefined }))
  }

  async function criarConta(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    setErroGeral(null)

    if (!crpValido(dados.crp)) {
      setErros({ crp: ERRO_CRP })
      return
    }

    setEnviando(true)
    try {
      if (google) {
        salvarSessao(await registrarGoogle(google.credencial, dados.nome, dados.crp))
        navigate('/agenda', { replace: true })
      } else {
        await registrar(dados)
        navigate('/login', { replace: true })
      }
    } catch (err) {
      if (err instanceof CadastroInvalidoError && Object.keys(err.porCampo).length > 0) {
        setErros(err.porCampo)
      } else if (err instanceof GoogleExpiradoError) {
        setErroGeral('O login do Google expirou. Volte ao login e entre com o Google de novo.')
      } else {
        setErroGeral('Não foi possível criar a conta agora. Tente de novo.')
      }
    } finally {
      setEnviando(false)
    }
  }

  return (
    <LayoutAcesso>
      <form className="acesso-cartao" onSubmit={criarConta}>
        <p className="sobretitulo">Primeiro acesso</p>
        <h2>Crie sua conta</h2>
        <p className="acesso-descricao">
          {google ? 'Só falta o seu CRP para começar.' : 'Preencha seus dados para começar.'}
        </p>

        <Campo rotulo="Nome completo" erro={erros.nome}>
          <input
            autoComplete="name"
            required
            value={dados.nome}
            onChange={(e) => alterar('nome', e.target.value)}
            aria-invalid={!!erros.nome}
          />
        </Campo>

        <Campo rotulo="CRP" erro={erros.crp}>
          <input
            required
            value={dados.crp}
            onChange={(e) => alterar('crp', e.target.value)}
            aria-invalid={!!erros.crp}
          />
        </Campo>

        <Campo rotulo="E-mail" erro={erros.email}>
          <input
            type="email"
            autoComplete="email"
            required
            readOnly={google !== undefined}
            value={dados.email}
            onChange={(e) => alterar('email', e.target.value)}
            aria-invalid={!!erros.email}
          />
        </Campo>

        {!google && (
          <Campo rotulo="Senha" erro={erros.senha}>
            <CampoSenha
              autoComplete="new-password"
              required
              value={dados.senha}
              onChange={(e) => alterar('senha', e.target.value)}
              aria-invalid={!!erros.senha}
            />
          </Campo>
        )}

        {erroGeral && (
          <p className="alerta" role="alert">
            <IconeAlerta width={16} height={16} /> {erroGeral}
          </p>
        )}

        <button type="submit" className="botao-primario" disabled={enviando}>
          {enviando ? 'Criando conta…' : 'Criar conta'}
        </button>

        <p className="acesso-rodape-form">
          Já tem uma conta? <Link to="/login">Entrar</Link>
        </p>
      </form>
    </LayoutAcesso>
  )
}
