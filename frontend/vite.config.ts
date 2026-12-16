import { defineConfig, loadEnv } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '');

  return {
    plugins: [react()],
    build: {
      sourcemap: false,
      cssCodeSplit: true,
      rollupOptions: {
        output: {
          manualChunks(id) {
            if (id.includes('node_modules/@mui') || id.includes('node_modules/@emotion')) {
              return 'mui-vendor';
            }
            if (id.includes('node_modules/@tanstack')) {
              return 'query-vendor';
            }
            if (id.includes('node_modules/axios')) {
              return 'http-vendor';
            }
          },
        },
      },
    },
    server: {
      port: 5173,
      proxy: {
        '/api': {
          target: env.VITE_API_PROXY_TARGET || 'http://localhost:5197',
          changeOrigin: true,
          secure: false,
        },
      },
    },
  };
});
