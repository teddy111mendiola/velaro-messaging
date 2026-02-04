import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";
import svgr from "vite-plugin-svgr";
import fs from "fs";
import path from "path";
import dns from "dns";

dns.setDefaultResultOrder("verbatim");
// https://vitejs.dev/config/
export default defineConfig({
  server: {
    open: "test.html",
    port: 9002,
    https: {
      key: fs.readFileSync("C:\\velaro\\cert.pem"),
      cert: fs.readFileSync("C:\\velaro\\cert.pem")
    }
  },
  resolve: {
    alias: [
      {
        find: "@",
        replacement: path.resolve(__dirname, "src")
      }
    ]
  },
  plugins: [
    react(),
    svgr({
      svgrOptions: {
        replaceAttrValues: { "#64748B": "currentColor" }
      }
    })
  ]
});
