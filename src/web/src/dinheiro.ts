const real = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' })

// 220 -> "R$ 220,00"
export const formatarReais = (valor: number) => real.format(valor)

// "220", "220,50", "R$ 1.220,50" -> número; inválido ou <= 0 -> null
export function lerReais(texto: string): number | null {
  const limpo = texto.replace(/R\$|\s/g, '').replace(/\./g, '').replace(',', '.')
  if (!/^\d+(\.\d{1,2})?$/.test(limpo)) return null
  const valor = Number(limpo)
  return valor > 0 ? valor : null
}
