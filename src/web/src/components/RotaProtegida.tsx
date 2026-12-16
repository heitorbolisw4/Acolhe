import { Navigate, Outlet } from 'react-router'
import { estaLogado } from '../auth.ts'

// F03: sem sessão, qualquer rota interna volta para o login.
export default function RotaProtegida() {
  return estaLogado() ? <Outlet /> : <Navigate to="/login" replace />
}
