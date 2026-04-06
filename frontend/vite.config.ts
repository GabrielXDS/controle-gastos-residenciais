import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// Configuração do Vite com proxy para redirecionar chamadas /api ao backend .NET
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      // Redireciona todas as requisições /api para o backend rodando na porta 5062
      '/api': {
        target: 'http://localhost:5062',
        changeOrigin: true,
      },
    },
  },
});
