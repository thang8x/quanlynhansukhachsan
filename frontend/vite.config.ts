import { fileURLToPath, URL } from 'node:url'
import { defineConfig, loadEnv } from 'vite'
import vue from '@vitejs/plugin-vue'
import tailwindcss from '@tailwindcss/vite'

export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '')
  // Backend ASP.NET Core chạy ở profile "http" (backend/README.md)
  const apiTarget = env.VITE_API_PROXY_TARGET || 'http://localhost:5188'

  return {
    plugins: [vue(), tailwindcss()],
    resolve: {
      alias: { '@': fileURLToPath(new URL('./src', import.meta.url)) },
    },
    server: {
      port: 5173,
      strictPort: true,
      proxy: {
        '/graphql': { target: apiTarget, changeOrigin: true },
        '/health': { target: apiTarget, changeOrigin: true },
        // Tải tệp có kiểm quyền (D5) – GET /tep/{loai}/{id}
        '/tep': { target: apiTarget, changeOrigin: true },
      },
    },
  }
})
