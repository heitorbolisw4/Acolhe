import type { TokenDeAcesso } from './api.ts'

const CHAVE = 'acolhe.auth'

interface Sessao {
  accessToken: string
  expiraEm: number
}

export function salvarSessao(token: TokenDeAcesso) {
  const sessao: Sessao = {
    accessToken: token.accessToken,
    expiraEm: Date.now() + token.expiresIn * 1000,
  }
  localStorage.setItem(CHAVE, JSON.stringify(sessao))
}

function lerSessao(): Sessao | null {
  try {
    const sessao = JSON.parse(localStorage.getItem(CHAVE) ?? 'null') as Sessao | null
    if (!sessao?.accessToken || sessao.expiraEm <= Date.now()) return null
    return sessao
  } catch {
    return null
  }
}

export function obterToken(): string | null {
  return lerSessao()?.accessToken ?? null
}

export function estaLogado(): boolean {
  return lerSessao() !== null
}

export function encerrarSessao() {
  localStorage.removeItem(CHAVE)
}
