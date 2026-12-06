// Точка входа фронтенда: index.html подключает этот файл как <script type="module">.
// Отсюда React "монтируется" в реальный DOM.
import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { CountriesPage } from "./components/CountriesPage";

// document.getElementById("root") возвращает HTMLElement | null — TypeScript не знает,
// что элемент точно существует в DOM. "!" после вызова (non-null assertion) говорит
// компилятору "доверься мне, он там есть" (действительно есть — см. <div id="root"> в index.html).
createRoot(document.getElementById("root")!).render(
  // StrictMode ничего не рендерит сам по себе — это режим только для разработки,
  // который специально дважды вызывает рендеры/эффекты, чтобы заранее ловить баги
  // (например, побочный эффект без правильной очистки). В сборке на прод лишних вызовов нет.
  <StrictMode>
    <CountriesPage />
  </StrictMode>,
);
