// Datas no fuso do navegador (a agenda mostra o horário local, BRT).

export function inicioDoDia(data: Date): Date {
  return new Date(data.getFullYear(), data.getMonth(), data.getDate())
}

export function somarDias(data: Date, dias: number): Date {
  return new Date(data.getFullYear(), data.getMonth(), data.getDate() + dias)
}

// Segunda-feira da semana da data.
export function inicioDaSemana(data: Date): Date {
  const dia = inicioDoDia(data)
  const desdeSegunda = (dia.getDay() + 6) % 7
  return somarDias(dia, -desdeSegunda)
}

export function mesmoDia(a: Date, b: Date): boolean {
  return (
    a.getFullYear() === b.getFullYear() && a.getMonth() === b.getMonth() && a.getDate() === b.getDate()
  )
}

export function minutosEntre(inicio: Date, fim: Date): number {
  return Math.round((fim.getTime() - inicio.getTime()) / 60000)
}

const hora = new Intl.DateTimeFormat('pt-BR', { hour: '2-digit', minute: '2-digit' })
const diaMes = new Intl.DateTimeFormat('pt-BR', { day: 'numeric', month: 'long' })
const diaMesAno = new Intl.DateTimeFormat('pt-BR', { day: 'numeric', month: 'long', year: 'numeric' })
const diaSemanaCurto = new Intl.DateTimeFormat('pt-BR', { weekday: 'short' })
const diaSemanaLongo = new Intl.DateTimeFormat('pt-BR', { weekday: 'long' })
const diaNumerico = new Intl.DateTimeFormat('pt-BR', { day: '2-digit', month: '2-digit' })

const maiuscula = (texto: string) => texto.charAt(0).toUpperCase() + texto.slice(1)

// "09:00"
export const formatarHora = (data: Date) => hora.format(data)

// "SEG"
export const formatarDiaSemanaCurto = (data: Date) =>
  diaSemanaCurto.format(data).replace('.', '').toUpperCase()

// "Quinta-feira, 17 de dezembro"
export const formatarDiaLongo = (data: Date) =>
  `${maiuscula(diaSemanaLongo.format(data))}, ${diaMes.format(data)}`

// "Qua., 16 de dezembro de 2026"
export const formatarDataCompleta = (data: Date) =>
  `${maiuscula(diaSemanaCurto.format(data))}, ${diaMesAno.format(data)}`

// "17/12"
export const formatarDiaNumerico = (data: Date) => diaNumerico.format(data)

// "14–18 de dezembro de 2026" ou "29 de dezembro – 2 de janeiro de 2027"
export function formatarIntervalo(inicio: Date, fim: Date): string {
  if (inicio.getMonth() === fim.getMonth() && inicio.getFullYear() === fim.getFullYear())
    return `${inicio.getDate()}–${diaMesAno.format(fim)}`
  return `${diaMes.format(inicio)} – ${diaMesAno.format(fim)}`
}

// valor de <input type="date"> e <input type="time">
export const valorData = (data: Date) =>
  `${data.getFullYear()}-${String(data.getMonth() + 1).padStart(2, '0')}-${String(data.getDate()).padStart(2, '0')}`

// "11/12/2026"
export const formatarDataCurta = (data: Date) => data.toLocaleDateString('pt-BR')

export function inicioDoMes(data: Date): Date {
  return new Date(data.getFullYear(), data.getMonth(), 1)
}

export function somarMeses(data: Date, meses: number): Date {
  return new Date(data.getFullYear(), data.getMonth() + meses, 1)
}

const mesAno = new Intl.DateTimeFormat('pt-BR', { month: 'long', year: 'numeric' })

// "Dezembro de 2026"
export const formatarMesAno = (data: Date) => maiuscula(mesAno.format(data))

export function inicioDoAno(data: Date): Date {
  return new Date(data.getFullYear(), 0, 1)
}

const nomeMes = new Intl.DateTimeFormat('pt-BR', { month: 'long' })

// "Março"
export const formatarMes = (data: Date) => maiuscula(nomeMes.format(data))
