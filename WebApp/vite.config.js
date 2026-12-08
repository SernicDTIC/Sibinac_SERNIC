import { defineConfig } from 'vite';

export default defineConfig({
  server: {
    port: 5173,
    proxy: {
      // API central do portal (ApiServer ASP.NET Core)
      '/api': {
        target: 'http://127.0.0.1:5080',
        changeOrigin: true,
      },
      // AuthApiService da app desktop (heartbeat + desbloqueio de módulos)
      '/desktop-api': {
        target: 'http://127.0.0.1:47832',
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/desktop-api/, ''),
      },
    },
  },
});
