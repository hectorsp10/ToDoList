import { connect } from 'node:net'
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

const localApi = 'https://localhost:7087'
// 127.0.0.1 and not localhost: Docker only publishes the port on IPv4.
const dockerApi = 'http://127.0.0.1:8080'

function isListening(url: string): Promise<boolean> {
  return new Promise((resolve) => {
    const socket = connect(Number(new URL(url).port), 'localhost')
    socket.once('connect', () => {
      socket.destroy()
      resolve(true)
    })
    socket.once('error', () => resolve(false))
  })
}

export default defineConfig(async () => {
  const target = process.env.API_URL ?? ((await isListening(localApi)) ? localApi : dockerApi)
  console.log(`API: ${target}`)

  return {
    plugins: [react()],
    server: {
      proxy: {
        // The ASP.NET Core development certificate is self-signed.
        '/api': { target, secure: false, changeOrigin: true },
      },
    },
  }
})
