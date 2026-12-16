import { ApiError } from "@/lib/api-client";

/** Человекочитаемое сообщение об ошибке мутации (для модалок). */
export function mutationErrorMessage(e: unknown): string {
  if (e instanceof ApiError) {
    if (e.status === 404) {
      return "Запись не найдена — возможно, её уже удалили. Обновите страницу.";
    }
    // Каталог общий: занятые Country/Series/Edition бэк удалять не даёт (см. CRUD_CONTRACT.md).
    if (e.status === 409) {
      return "Нельзя удалить: есть связанные записи.";
    }
    if (e.status === 400) {
      return "Проверьте поля: данные не прошли валидацию на сервере.";
    }
    return `Ошибка сервера: ${e.status} ${e.statusText}.`;
  }
  return "Не удалось выполнить запрос. Проверьте, запущен ли бэкенд.";
}
