import { encerrarSessao, obterToken } from './auth.ts'

export const API_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5192'

// Erro de uma chamada à API, com a mensagem que ela devolveu.
export class ApiError extends Error {
  readonly status: number

  constructor(status: number, mensagem: string) {
    super(mensagem)
    this.status = status
  }
}

// A API responde erros como texto JSON ("Paciente não Localizado") ou
// ProblemDetails ({ detail, title }).
async function mensagemDeErro(resposta: Response): Promise<string> {
  const corpo: unknown = await resposta.json().catch(() => null)
  if (typeof corpo === 'string') return corpo
  if (corpo && typeof corpo === 'object') {
    const problema = corpo as { detail?: string; title?: string }
    if (problema.detail) return problema.detail
    if (problema.title) return problema.title
  }
  return `Erro ${resposta.status}`
}

// fetch autenticado: manda o token e, se a sessão expirou (401), volta ao login.
export async function apiFetch<T>(caminho: string, init: RequestInit = {}): Promise<T> {
  const token = obterToken()
  const resposta = await fetch(`${API_URL}${caminho}`, {
    ...init,
    headers: {
      ...(init.body ? { 'Content-Type': 'application/json' } : {}),
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...init.headers,
    },
  })

  if (resposta.status === 401) {
    encerrarSessao()
    window.location.assign('/login')
    throw new ApiError(401, 'Sessão expirada')
  }
  if (!resposta.ok) throw new ApiError(resposta.status, await mensagemDeErro(resposta))
  if (resposta.status === 204) return undefined as T

  const texto = await resposta.text()
  return (texto ? JSON.parse(texto) : undefined) as T
}
