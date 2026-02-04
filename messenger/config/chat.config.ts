import { resolve } from "path";
import { defineConfig } from "vite";
import svgr from "vite-plugin-svgr";
// https://vitejs.dev/config/

export default defineConfig({
  build: {
    emptyOutDir: false,
    sourcemap: true,
    assetsDir: "messenger",
    outDir: resolve(__dirname, "..", "..", "client", "dist"),
    rollupOptions: {
      input: {
        chat: resolve(__dirname, "..", "chat.html")
      }
    }
  },
  resolve: {
    alias: [
      {
        find: "@",
        replacement: resolve(__dirname, "..", "src")
      }
    ]
  },
  plugins: [
    svgr({
      include: "**/*.svg?react",
      svgrOptions: {
        replaceAttrValues: { "#64748B": "currentColor" }
      }
    })
  ]
});
