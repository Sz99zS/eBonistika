import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

// Порт 5000 взят из EBonistika.API/Properties/launchSettings.json (профиль "http").
// Браузер ходит на тот же origin (http://localhost:5173/api/...),
// а Vite dev-сервер пересылает запрос на ASP.NET API, поэтому CORS не нужен.
export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      "/api": "http://localhost:5000",
    },
  },
});
