import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { CountriesPage } from "./components/CountriesPage";

createRoot(document.getElementById("root")!).render(
  <StrictMode>
    <CountriesPage />
  </StrictMode>,
);
