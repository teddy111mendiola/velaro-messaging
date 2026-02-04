import svgr from "vite-plugin-svgr";
import { defineConfig } from "vite";
import path, { resolve } from "path";
import visualizer from "rollup-plugin-visualizer";

// https://vitejs.dev/config/
export default defineConfig({
  build: {
    assetsDir: "client",
    sourcemap: true,
    chunkSizeWarningLimit: 1000,

    rollupOptions: {
      onwarn(warning, warn) {
        if (warning.code === "MODULE_LEVEL_DIRECTIVE") {
          return;
        }
        warn(warning);
      },
      input: {
        app: "./index.html",
        notificationWorker: "./notificationWorker.js"
      },
      output: {
        entryFileNames: (assetInfo) =>
          assetInfo.name === "notificationWorker"
            ? "[name].js"
            : "client/[name]-[hash].js"
      },
      plugins: [
        visualizer({
          filename: resolve(__dirname, "..", "rollup_analysis.html"),
          template: "treemap",
          sourcemap: true
        })
      ]
    }
  },
  resolve: {
    alias: [
      {
        find: "@",
        replacement: path.resolve(__dirname, "..", "./src")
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
