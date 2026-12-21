import { obterLinkLembrete } from './api.ts'

// RF15: a mensagem vem pronta da API. A aba abre já no clique, para o
// navegador não bloquear o pop-up, e recebe o link quando a API responde.
// Se a API falhar, fecha a aba e repassa o erro.
export async function abrirLembreteWhatsApp(consultaId: number): Promise<void> {
  const aba = window.open('', '_blank')
  try {
    const url = await obterLinkLembrete(consultaId)
    if (aba) {
      aba.opener = null
      aba.location.href = url
    } else {
      window.open(url, '_blank', 'noopener')
    }
  } catch (erro) {
    aba?.close()
    throw erro
  }
}
