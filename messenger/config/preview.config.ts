/**
 * preview.ts needs a separate config so it can be built without
 * including a file hash.
 */

import { resolve } from "path";
import { defineConfig } from "vite";
import svgr from "vite-plugin-svgr";
// https://vitejs.dev/config/

export default defineConfig({
  build: {
    emptyOutDir: false,
    sourcemap: true,
    outDir: resolve(__dirname, "..", "..", "client", "dist", "messenger"),
    rollupOptions: {
      input: {
        preview: resolve(__dirname, "..", "src", "preview.ts")
      },
      output: {
        entryFileNames: "[name].js",
        format: "iife"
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
