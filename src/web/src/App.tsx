import { Navigate, Route, Routes } from 'react-router'
import LayoutApp from './components/LayoutApp.tsx'
import RotaProtegida from './components/RotaProtegida.tsx'
import Agenda from './pages/Agenda.tsx'
import Cadastro from './pages/Cadastro.tsx'
import Login from './pages/Login.tsx'
import Pacientes from './pages/Pacientes.tsx'
import PerfilPaciente from './pages/PerfilPaciente.tsx'
import Pagamentos from './pages/Pagamentos.tsx'

function App() {
  return (
    <Routes>
      <Route path="/cadastro" element={<Cadastro />} />
      <Route path="/login" element={<Login />} />

      <Route element={<RotaProtegida />}>
        <Route element={<LayoutApp />}>
          <Route path="/agenda" element={<Agenda />} />
          <Route path="/pacientes" element={<Pacientes />} />
          <Route path="/pacientes/:id" element={<PerfilPaciente />} />
          <Route path="/pagamentos" element={<Pagamentos />} />
        </Route>
      </Route>

      <Route path="*" element={<Navigate to="/agenda" replace />} />
    </Routes>
  )
}

export default App
