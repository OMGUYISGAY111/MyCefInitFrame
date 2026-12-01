import vue from '@vitejs/plugin-vue'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [vue()],
  server: {
    // 端口固定：C# 侧 AppEnvironment.DefaultDevServerUrl 硬编码了 5173，
    // 被占用时宁可直接报错，也不要悄悄换成 5174 导致 CEF 打开空白页。
    port: 5173,
    strictPort: true,
  },
})
