# BUG ARENA — система учета игровых баг-репортов
Объедков Владислав Игоревич, ОКИП-22409МОпрог. Предметная область 30.

## Запуск
Установить .NET 8 SDK. В Windows запустить START.bat или выполнить `dotnet run --urls http://localhost:5080` в папке проекта. Открыть http://localhost:5080. Swagger: http://localhost:5080/swagger. При первом запуске нужен интернет для восстановления пакета Swagger.

## Архитектура
- Models — модель BugReport, enum ReportStatus.
- Repositories — интерфейс и JSON-репозиторий, System.Text.Json, асинхронное чтение и запись.
- Services — бизнес-логика и валидация.
- Controllers — ASP.NET Core REST API.
- wwwroot — веб-интерфейс, JavaScript fetch, HTML и CSS.
- Data/reports.json — демонстрационные записи вымышленных игр.
- Program.cs — настройка DI (Singleton), Swagger и сервера.

## API
GET /api/reports; GET /api/reports/{id}; POST /api/reports; PUT /api/reports/{id}; PUT /api/reports/{id}/status; DELETE /api/reports/{id}.

## Проверка
`dotnet run -- --demo` — демонстрация создания объекта и смены статуса без записи в файл. Затем запустить сервер, открыть Swagger, добавить репорт, изменить его, поменять статус, удалить, перезапустить сервер и проверить сохранение оставшихся записей. Для отчета сделать шесть реальных снимков: консоль demo, JSON, Swagger, главный экран, новый репорт, итоговый сценарий.

Учебное локальное приложение без авторизации. Не размещать публично как работающий сервис без дополнительной защиты.
