// Mesma regra do domínio (Psicologo.ValidCrp): "06/12345", com "CRP" opcional
// na frente, e região de 01 a 24.
const FORMATO_CRP = /^(?:CRP\s*)?([0-9]{2})\/([0-9]{5})$/i

export function crpValido(crp: string): boolean {
  const match = FORMATO_CRP.exec(crp.trim())
  if (!match) return false
  const regiao = Number(match[1])
  return regiao >= 1 && regiao <= 24
}
