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
