// Mesma regra do domínio (Paciente.NormalizeTelefone, RN07): DDD + número,
// 10 ou 11 dígitos. Aceita formatação e o 55 do Brasil na frente.
export function digitosTelefone(telefone: string): string | null {
  let digitos = telefone.replace(/[\s().+-]/g, '')
  if (!/^\d+$/.test(digitos)) return null
  if ((digitos.length === 12 || digitos.length === 13) && digitos.startsWith('55'))
    digitos = digitos.slice(2)
  return digitos.length === 10 || digitos.length === 11 ? digitos : null
}

// "11955842031" -> "(11) 95584-2031"
export function formatarTelefone(digitos: string): string {
  const ddd = digitos.slice(0, 2)
  const numero = digitos.slice(2)
  const corte = numero.length - 4
  return `(${ddd}) ${numero.slice(0, corte)}-${numero.slice(corte)}`
}
