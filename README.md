# WeatherProxy — Прокси-сервис погоды

API-обёртка над внешним сервисом (open-meteo.com) с кэшированием ответов и устойчивостью к ошибкам.

## Стек технологий
- .NET 8
- ASP.NET Core Web API
- IHttpClientFactory 
- IMemoryCache
- Swagger

## Функциональные возможности
- GET /api/weather?city=... — возвращает текущую температуру и описание погоды для указанного города.
- Кэширование результатов в памяти: данные по городу хранятся 10 минут.
- Таймаут обращения к внешнему API строго ограничен 5 секундами.
- При недоступности внешнего сервиса возвращается HTTP 502 Bad Gateway с понятным сообщением.
- Валидация входных данных: параметр city является обязательным (HTTP 400 при отсутствии).
- При вводе несуществующего города возвращается HTTP 404 Not Found.

## Быстрый старт

1. Клонируйте репозиторий и перейдите в директорию проекта:
```bash
git clone <>
cd WeatherProxy
```

2. Восстановите зависимости и запустите проект одной командой:
```bash
dotnet run
```

3. После запуска сервис будет доступен по адресу:
- API: http://localhost:5000 (или https://localhost:5xxx)
- Swagger UI: http://localhost:5000/swagger

## Примеры запросов

### 1. Успешный запрос (первый вызов, кэш пуст)
```bash
curl "http://localhost:5000/api/weather?city=Moscow"
```
Ответ (HTTP 200 OK):
```json
{
  "city": "Москва",
  "temperatureC": -2.4,
  "description": "Снег",
  "retrievedAt": "2026-12-08T10:05:12.345Z",
  "fromCache": false
}
```
В логах приложения будет зафиксировано обращение к внешнему API.

### 2. Повторный запрос (данные из кэша)
```bash
curl "http://localhost:5000/api/weather?city=Moscow"
```
Ответ (HTTP 200 OK):
```json
{
  "city": "Москва",
  "temperatureC": -2.4,
  "description": "Снег",
  "retrievedAt": "2026-12-08T10:05:12.345Z",
  "fromCache": true
}
```
В логах приложения будет зафиксировано использование кэша, обращения к внешнему API не происходит.

### 3. Отсутствие обязательного параметра
```bash
curl "http://localhost:5000/api/weather"
```
Ответ (HTTP 400 Bad Request):
```json
{
  "error": "Параметр 'city' обязателен и не может быть пустым."
}
```

### 4. Город не найден
```bash
curl "http://localhost:5000/api/weather?city=Atlantis12345"
```
Ответ (HTTP 404 Not Found):
```json
{
  "error": "Город 'Atlantis12345' не найден."
}
```

### 5. Недоступность внешнего API
При разрыве соединения или таймауте сервис вернёт:
Ответ (HTTP 502 Bad Gateway):
```json
{
  "error": "Внешний погодный сервис недоступен. Попробуйте позже.",
  "detail": "The request was canceled due to the configured HttpClient.Timeout of 5 seconds elapsing."
}
```

<img width="1682" height="885" alt="image" src="https://github.com/user-attachments/assets/8174ded7-d281-4fc8-926e-67be2e625e29" />

<img width="1713" height="808" alt="image" src="https://github.com/user-attachments/assets/01c06502-1147-49e3-9ce8-6ed77a11375b" />

Взято через кеш

