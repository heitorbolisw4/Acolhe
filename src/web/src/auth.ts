import type { TokenDeAcesso } from './api.ts'

const CHAVE = 'acolhe.auth'

export function salvarSessao(token: TokenDeAcesso) {
  localStorage.setItem(CHAVE, JSON.stringify(token))
}
