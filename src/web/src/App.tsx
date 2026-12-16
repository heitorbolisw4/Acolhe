import { Navigate, Route, Routes } from 'react-router'
import Agenda from './pages/Agenda.tsx'
import Cadastro from './pages/Cadastro.tsx'
import Login from './pages/Login.tsx'

function App() {
  return (
    <Routes>
      <Route path="/cadastro" element={<Cadastro />} />
      <Route path="/login" element={<Login />} />
      <Route path="/agenda" element={<Agenda />} />
      <Route path="*" element={<Navigate to="/login" replace />} />
    </Routes>
  )
}

export default App
