import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

const target = 'http://localhost:5109';
export default defineConfig({
  plugins: [react()],
  server: { port: 3000, strictPort: true, proxy: { '/api': target, '/hubs': { target, ws: true } } },
});
