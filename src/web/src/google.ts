// Google Identity Services: o botão abre o popup do Google e devolve um ID token,
// que a API valida. Só o Client ID (público) entra no front; a client secret, nunca.
const CLIENT_ID = import.meta.env.VITE_GOOGLE_CLIENT_ID
const URL_SCRIPT = 'https://accounts.google.com/gsi/client?hl=pt-BR'

interface GoogleId {
  initialize(config: { client_id: string; callback: (r: { credential: string }) => void }): void
  renderButton(
    alvo: HTMLElement,
    opcoes: { theme: 'outline'; size: 'large'; text: 'continue_with'; width: number },
  ): void
}

declare global {
  interface Window {
    google?: { accounts: { id: GoogleId } }
  }
}

export const googleConfigurado = Boolean(CLIENT_ID)

let aoReceberCredencial: (credencial: string) => void = () => {}
let carregando: Promise<GoogleId> | null = null

// Carrega o script e chama initialize uma vez só, como a doc do Google pede.
function carregarGoogle(): Promise<GoogleId> {
  carregando ??= new Promise<GoogleId>((resolve, reject) => {
    const script = document.createElement('script')
    script.src = URL_SCRIPT
    script.async = true
    script.onload = () => {
      const id = window.google?.accounts.id
      if (!id) return reject(new Error('Script do Google sem accounts.id'))
      id.initialize({ client_id: CLIENT_ID, callback: (r) => aoReceberCredencial(r.credential) })
      resolve(id)
    }
    script.onerror = () => {
      script.remove()
      reject(new Error('Script do Google não carregou'))
    }
    document.head.append(script)
  }).catch((err: unknown) => {
    carregando = null // deixa tentar de novo na próxima vez
    throw err
  })
  return carregando
}

export function definirAoReceberCredencial(callback: (credencial: string) => void) {
  aoReceberCredencial = callback
}

export async function desenharBotaoGoogle(alvo: HTMLElement): Promise<void> {
  const id = await carregarGoogle()
  // 400 é a largura máxima que o Google aceita
  const width = Math.min(400, Math.floor(alvo.clientWidth))
  id.renderButton(alvo, { theme: 'outline', size: 'large', text: 'continue_with', width })
}
