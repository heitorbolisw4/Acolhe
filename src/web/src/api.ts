const API_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5192'

export interface TokenDeAcesso {
  tokenType: string
  accessToken: string
  expiresIn: number
  refreshToken: string
}

export class CredenciaisInvalidasError extends Error {}

// RF02: POST /login com e-mail e senha. A API responde 401 quando não confere.
export async function login(email: string, password: string): Promise<TokenDeAcesso> {
  const resposta = await fetch(`${API_URL}/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ email, password }),
  })

  if (resposta.status === 401) throw new CredenciaisInvalidasError()
  if (!resposta.ok) throw new Error(`Falha no login (${resposta.status})`)

  return resposta.json()
}

export interface DadosCadastro {
  nome: string
  crp: string
  email: string
  senha: string
}

export type CampoCadastro = keyof DadosCadastro

// Erros da API já separados por campo do formulário.
export class CadastroInvalidoError extends Error {
  readonly porCampo: Partial<Record<CampoCadastro, string>>

  constructor(porCampo: Partial<Record<CampoCadastro, string>>) {
    super('Cadastro inválido')
    this.porCampo = porCampo
  }
}

// Códigos de erro do ASP.NET Identity que vêm no ValidationProblem do /registrar.
function campoDoErroIdentity(codigo: string): CampoCadastro | null {
  if (codigo.startsWith('Password')) return 'senha'
  if (codigo.includes('Email') || codigo.includes('UserName')) return 'email'
  return null
}

function mensagemDoErroIdentity(codigo: string): string {
  if (codigo === 'DuplicateEmail' || codigo === 'DuplicateUserName')
    return 'Este e-mail já tem uma conta.'
  if (codigo.includes('Email') || codigo.includes('UserName')) return 'Informe um e-mail válido.'
  return 'A senha precisa de 6 caracteres ou mais, com letra maiúscula, minúscula, número e símbolo.'
}

// RF01: POST /registrar com nome, CRP, e-mail e senha. Responde 201 quando cria.
export async function registrar(dados: DadosCadastro): Promise<void> {
  const resposta = await fetch(`${API_URL}/registrar`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      nome: dados.nome,
      crp: dados.crp,
      email: dados.email,
      passwordHash: dados.senha,
    }),
  })

  if (resposta.ok) return
  if (resposta.status !== 400) throw new Error(`Falha no cadastro (${resposta.status})`)

  const problema = await resposta.json().catch(() => ({}))
  const porCampo: Partial<Record<CampoCadastro, string>> = {}

  // Identity: { errors: { CodigoDoErro: [descrição] } }
  for (const codigo of Object.keys(problema.errors ?? {})) {
    const campo = campoDoErroIdentity(codigo)
    if (campo && !porCampo[campo]) porCampo[campo] = mensagemDoErroIdentity(codigo)
  }

  // Domínio (DomainException): { detail: "O CRP informado está inválido" }
  const detalhe: string = problema.detail ?? ''
  if (/CRP/i.test(detalhe)) porCampo.crp = detalhe
  else if (/nome/i.test(detalhe)) porCampo.nome = detalhe

  throw new CadastroInvalidoError(porCampo)
}
