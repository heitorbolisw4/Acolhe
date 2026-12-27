import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    // Mesma origem liberada no CORS da API (PoliticasFrontEndDev).
    port: 5193,
    strictPort: true,
    // o botão do Google exige este header quando a página roda em http://localhost
    headers: { 'Referrer-Policy': 'no-referrer-when-downgrade' },
  },
})
