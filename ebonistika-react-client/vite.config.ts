import { defineConfig } from "vite"; // defineConfig даёт автодополнение/проверку типов конфига
import react from "@vitejs/plugin-react"; // плагин, который умеет собирать .tsx / JSX

// Порт 5000 взят из EBonistika.API/Properties/launchSettings.json (профиль "http").
// Браузер ходит на тот же origin (http://localhost:5173/api/...),
// а Vite dev-сервер пересылает запрос на ASP.NET API, поэтому CORS не нужен.
export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      // Любой запрос вида /api/что-угодно с фронтенда (localhost:5173) Vite молча
      // перенаправит на localhost:5000 — браузер и не узнает, что это другой сервер.
      "/api": "http://localhost:5000",
    },
  },
});
