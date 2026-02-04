import { resolve } from "path";
import { defineConfig } from "vite";
import svgr from "vite-plugin-svgr";
// https://vitejs.dev/config/

export default defineConfig({
  build: {
    emptyOutDir: false,
    outDir: resolve(__dirname, "..", "..", "client", "dist"),
    rollupOptions: {
      input: {
        test: resolve(__dirname, "..", "test.html"),
        embed_wave: resolve(__dirname, "..", "example_embed_wave.html"),
        embed_business: resolve(__dirname, "..", "example_embed_business.html"),
        preview: resolve(__dirname, "..", "example_preview.html"),
        test_web_messenger: resolve(__dirname, "..", "test_web_messenger.html"),
        example_embed: resolve(__dirname, "..", "example_embed.html")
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
