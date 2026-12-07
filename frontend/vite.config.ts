import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    // The browser calls /api on the Vite server, which forwards to the ASP.NET API.
    // Same origin for the browser, so no CORS set-up is needed in development.
    proxy: {
      '/api': 'http://localhost:5283',
    },
  },
})
