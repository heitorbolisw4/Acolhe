import { API_URL, apiFetch } from './http.ts'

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

// O que a API leu do token do Google, para preencher a próxima tela.
export interface ContaGoogle {
  credencial: string
  email: string
  nome: string
}

// 404: esta conta Google ainda não tem cadastro (falta o CRP).
export class GoogleSemContaError extends Error {
  readonly conta: ContaGoogle

  constructor(conta: ContaGoogle) {
    super('Google sem conta')
    this.conta = conta
  }
}

// 409: o e-mail já tem conta com senha; a senha confirma que é a mesma pessoa.
export class GoogleEmailComSenhaError extends Error {
  readonly conta: ContaGoogle

  constructor(conta: ContaGoogle) {
    super('E-mail já tem conta com senha')
    this.conta = conta
  }
}

// 401: o token do Google dura 1 hora.
export class GoogleExpiradoError extends Error {}

function postar(caminho: string, corpo: object): Promise<Response> {
  return fetch(`${API_URL}${caminho}`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(corpo),
  })
}

// POST /login/google com o ID token que o botão do Google entregou.
export async function loginGoogle(credencial: string): Promise<TokenDeAcesso> {
  const resposta = await postar('/login/google', { credencial })
  if (resposta.ok) return resposta.json()

  if (resposta.status === 404 || resposta.status === 409) {
    const { email, nome } = await resposta.json().catch(() => ({}))
    // sem e-mail, o 404 veio de outro lugar (rota inexistente, proxy)
    if (email) {
      const conta = { credencial, email, nome: nome ?? '' }
      throw resposta.status === 404 ? new GoogleSemContaError(conta) : new GoogleEmailComSenhaError(conta)
    }
  }
  throw new Error(`Falha no login com Google (${resposta.status})`)
}

// POST /login/google/vincular: liga o Google à conta que já existe com o mesmo e-mail.
export async function vincularGoogle(credencial: string, senha: string): Promise<TokenDeAcesso> {
  const resposta = await postar('/login/google/vincular', { credencial, senha })
  if (resposta.status === 401) throw new GoogleExpiradoError()
  if (resposta.status === 403) throw new CredenciaisInvalidasError()
  if (!resposta.ok) throw new Error(`Falha ao ligar o Google (${resposta.status})`)
  return resposta.json()
}

export interface DadosCadastro {
  nome: string
  crp: string
  email: string
  senha: string
}

export type CampoCadastro = keyof DadosCadastro

// Erros da API já separados por campo do formulário.
export class CadastroInvalidoError extends Error {
  readonly porCampo: Partial<Record<CampoCadastro, string>>

  constructor(porCampo: Partial<Record<CampoCadastro, string>>) {
    super('Cadastro inválido')
    this.porCampo = porCampo
  }
}

// Códigos de erro do ASP.NET Identity que vêm no ValidationProblem do /registrar.
function campoDoErroIdentity(codigo: string): CampoCadastro | null {
  if (codigo.startsWith('Password')) return 'senha'
  if (codigo.includes('Email') || codigo.includes('UserName')) return 'email'
  return null
}

function mensagemDoErroIdentity(codigo: string): string {
  if (codigo === 'DuplicateEmail' || codigo === 'DuplicateUserName')
    return 'Este e-mail já tem uma conta.'
  if (codigo.includes('Email') || codigo.includes('UserName')) return 'Informe um e-mail válido.'
  return 'A senha precisa de 6 caracteres ou mais, com letra maiúscula, minúscula, número e símbolo.'
}

// RF01: POST /registrar com nome, CRP, e-mail e senha. Responde 201 quando cria.
export async function registrar(dados: DadosCadastro): Promise<void> {
  const resposta = await fetch(`${API_URL}/registrar`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      nome: dados.nome,
      crp: dados.crp,
      email: dados.email,
      passwordHash: dados.senha,
    }),
  })

  if (!resposta.ok) throw await erroDoCadastro(resposta)
}

// POST /registrar/google: o e-mail vem do token. Já devolve a sessão, sem passar pelo login.
export async function registrarGoogle(credencial: string, nome: string, crp: string): Promise<TokenDeAcesso> {
  const resposta = await postar('/registrar/google', { credencial, nome, crp })
  if (resposta.status === 401) throw new GoogleExpiradoError()
  if (!resposta.ok) throw await erroDoCadastro(resposta)
  return resposta.json()
}

async function erroDoCadastro(resposta: Response): Promise<Error> {
  if (resposta.status !== 400) return new Error(`Falha no cadastro (${resposta.status})`)

  const problema = await resposta.json().catch(() => ({}))
  const porCampo: Partial<Record<CampoCadastro, string>> = {}

  // Identity: { errors: { CodigoDoErro: [descrição] } }
  for (const codigo of Object.keys(problema.errors ?? {})) {
    const campo = campoDoErroIdentity(codigo)
    if (campo && !porCampo[campo]) porCampo[campo] = mensagemDoErroIdentity(codigo)
  }

  // Domínio (DomainException): { detail: "O CRP informado está inválido" }
  const detalhe: string = problema.detail ?? ''
  if (/CRP/i.test(detalhe)) porCampo.crp = detalhe
  else if (/nome/i.test(detalhe)) porCampo.nome = detalhe

  return new CadastroInvalidoError(porCampo)
}

// ---------- Pacientes ----------

export interface PacienteResumo {
  id: number
  nome: string
  telefone: string
}

// RF05: GET /psicologo/pacientes?nome=  (busca por parte do nome)
export function listarPacientes(nome?: string): Promise<PacienteResumo[]> {
  const busca = nome?.trim() ? `?nome=${encodeURIComponent(nome.trim())}` : ''
  return apiFetch(`/psicologo/pacientes${busca}`)
}

export interface NovoPaciente {
  nome: string
  telefone: string
  obs: string
}

// RF04: POST /paciente/criar  (nome, telefone com DDD e observações)
export function criarPaciente(paciente: NovoPaciente): Promise<number> {
  return apiFetch('/paciente/criar', {
    method: 'POST',
    body: JSON.stringify({ ...paciente, obs: paciente.obs.trim() || null }),
  })
}

// RF06: PUT /paciente/editar/{id}  (nome, telefone e observações; 204. 404 se o
// paciente não for do psicólogo logado)
export function editarPaciente(id: number, paciente: NovoPaciente): Promise<void> {
  return apiFetch(`/paciente/editar/${id}`, {
    method: 'PUT',
    body: JSON.stringify({ ...paciente, obs: paciente.obs.trim() || null }),
  })
}

// ---------- Consultas ----------

// Mesma ordem do enum StatusConsulta da API.
export const STATUS = ['Pendente', 'Confirmada', 'Cancelada', 'Realizada'] as const
export type Status = (typeof STATUS)[number]

export interface Consulta {
  id: number
  inicio: Date
  fim: Date
  status: Status
  obs: string | null
  pacienteId: number
  pacienteNome: string | null
}

interface ConsultaApi {
  id: number
  inicio: string
  fim: string
  status: number
  obs: string | null
  pacienteId: number
  pacienteNome: string | null
}

// RF10: GET /psicologo/consultas?de=&ate=  (consultas que começam no intervalo;
// sem intervalo, todas)
export async function listarConsultas(de?: Date, ate?: Date): Promise<Consulta[]> {
  const busca =
    de && ate
      ? `?de=${encodeURIComponent(de.toISOString())}&ate=${encodeURIComponent(ate.toISOString())}`
      : ''
  const consultas = await apiFetch<ConsultaApi[]>(`/psicologo/consultas${busca}`)
  return consultas.map((c) => ({
    ...c,
    inicio: new Date(c.inicio),
    fim: new Date(c.fim),
    status: STATUS[c.status] ?? 'Pendente',
  }))
}

// RF15: POST /consultas/lembrete/{id}  (a API monta a mensagem e devolve o
// link do WhatsApp Web com o telefone do paciente)
export async function obterLinkLembrete(id: number): Promise<string> {
  const { url } = await apiFetch<{ url: string }>(`/consultas/lembrete/${id}`, { method: 'POST' })
  return url
}

// ---------- Perfil do paciente ----------

// Consulta como aparece no perfil: o paciente já é o do perfil.
export type ConsultaDoPaciente = Omit<Consulta, 'pacienteId' | 'pacienteNome'>

export interface PerfilPaciente {
  id: number
  nome: string
  telefone: string
  obs: string | null
  proximasConsultas: ConsultaDoPaciente[]
  historico: ConsultaDoPaciente[]
}

type ConsultaDoPacienteApi = Omit<ConsultaApi, 'pacienteId' | 'pacienteNome'>

const paraConsultaDoPaciente = (c: ConsultaDoPacienteApi): ConsultaDoPaciente => ({
  ...c,
  inicio: new Date(c.inicio),
  fim: new Date(c.fim),
  status: STATUS[c.status] ?? 'Pendente',
})

// RF07: GET /paciente/{id}  (dados, próximas consultas e histórico; 404 se o
// paciente não for do psicólogo logado)
export async function obterPerfilPaciente(id: number): Promise<PerfilPaciente> {
  const perfil = await apiFetch<
    Omit<PerfilPaciente, 'proximasConsultas' | 'historico'> & {
      proximasConsultas: ConsultaDoPacienteApi[]
      historico: ConsultaDoPacienteApi[]
    }
  >(`/paciente/${id}`)
  return {
    ...perfil,
    proximasConsultas: perfil.proximasConsultas.map(paraConsultaDoPaciente),
    historico: perfil.historico.map(paraConsultaDoPaciente),
  }
}

// Durações oferecidas nos formulários de consulta, em minutos.
export const DURACOES = [30, 45, 50, 60, 90]

export interface NovaConsulta {
  inicio: Date
  duracaoMin: number
  obs: string
  pacienteId: number
}

function comoTimeSpan(minutos: number): string {
  const h = String(Math.floor(minutos / 60)).padStart(2, '0')
  const m = String(minutos % 60).padStart(2, '0')
  return `${h}:${m}:00`
}

// RF08/RF09: POST /consultas/criar. Horário em conflito volta 409.
export function criarConsulta(consulta: NovaConsulta): Promise<number> {
  return apiFetch('/consultas/criar', {
    method: 'POST',
    body: JSON.stringify({
      inicio: consulta.inicio.toISOString(),
      duracao: comoTimeSpan(consulta.duracaoMin),
      obs: consulta.obs.trim() || null,
      pacienteId: consulta.pacienteId,
    }),
  })
}

// RF11: POST /consultas/cancelar/{id}
export function cancelarConsulta(id: number): Promise<void> {
  return apiFetch(`/consultas/cancelar/${id}`, { method: 'POST' })
}

// RF12: POST /consultas/remarcar/{id}  (nova data/hora e duração)
export function remarcarConsulta(id: number, inicio: Date, duracaoMin: number): Promise<void> {
  return apiFetch(`/consultas/remarcar/${id}`, {
    method: 'POST',
    body: JSON.stringify({ inicio: inicio.toISOString(), duracao: comoTimeSpan(duracaoMin), obs: null }),
  })
}

// RF11: POST /consultas/confirmar/{id}  (só Pendente)
export function confirmarConsulta(id: number): Promise<void> {
  return apiFetch(`/consultas/confirmar/${id}`, { method: 'POST' })
}

// RF11: POST /consultas/realizar/{id}  (RN04: só Confirmada). A API já cria o
// pagamento em aberto com o valor da consulta.
export function realizarConsulta(id: number, valor: number): Promise<number> {
  return apiFetch(`/consultas/realizar/${id}`, {
    method: 'POST',
    body: JSON.stringify({ valor }),
  })
}

// ---------- Pagamentos ----------

// Mesma ordem do enum StatusPagamento da API.
const STATUS_PAGAMENTO = ['EmAberto', 'Realizado'] as const
export type StatusPagamento = (typeof STATUS_PAGAMENTO)[number]

// Mesma ordem do enum FormaPagamento da API (RF13).
export const FORMAS_PAGAMENTO = ['Pix', 'Dinheiro', 'Cartao'] as const
export type FormaPagamento = (typeof FORMAS_PAGAMENTO)[number]

export const ROTULO_FORMA_PAGAMENTO: Record<FormaPagamento, string> = {
  Pix: 'Pix',
  Dinheiro: 'Dinheiro',
  Cartao: 'Cartão',
}

export interface Pagamento {
  id: number
  consultaId: number
  status: StatusPagamento
  valor: number
  data: Date | null
  forma: FormaPagamento | null
}

interface PagamentoApi {
  id: number
  consultaId: number
  status: number
  valor: number
  data: string | null
  forma: number | null
}

// RF14: GET /pagamento?status=EmAberto  (sem status, todos)
export async function listarPagamentos(status?: StatusPagamento): Promise<Pagamento[]> {
  const busca = status ? `?status=${status}` : ''
  const pagamentos = await apiFetch<PagamentoApi[]>(`/pagamento${busca}`)
  return pagamentos.map((p) => ({
    ...p,
    status: STATUS_PAGAMENTO[p.status] ?? 'EmAberto',
    data: p.data ? new Date(p.data) : null,
    forma: p.forma === null ? null : (FORMAS_PAGAMENTO[p.forma] ?? null),
  }))
}

// RF13: POST /pagamento/quitar/{id}  (data e forma do pagamento; RN06: data não pode ser no futuro)
export function quitarPagamento(id: number, data: Date, forma: FormaPagamento): Promise<void> {
  return apiFetch(`/pagamento/quitar/${id}`, {
    method: 'POST',
    body: JSON.stringify({ data: data.toISOString(), forma: FORMAS_PAGAMENTO.indexOf(forma) }),
  })
}
