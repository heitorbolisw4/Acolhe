import { Navigate, Route, Routes } from 'react-router'
import Agenda from './pages/Agenda.tsx'
import Login from './pages/Login.tsx'

function App() {
  return (
    <Routes>
      <Route path="/login" element={<Login />} />
      <Route path="/agenda" element={<Agenda />} />
      <Route path="*" element={<Navigate to="/login" replace />} />
    </Routes>
  )
}

export default App
