**Tubik — простой видеохостинг**

**Что нужно установить**

- [.NET SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/)

## Структура проекта

```text
Tubik_video/
├── Tubik.Api/                     Сервер на ASP.NET Core (.NET 8)
│   ├── Program.cs                 Запуск сервера, CORS и подключение маршрутов
│   ├── Storage/JsonDataStore.cs   Чтение и сохранение данных в JSON
│   ├── Endpoints/
│   │   ├── AccountEndpoints.cs    Регистрация и вход
│   │   └── VideoEndpoints.cs      Список, загрузка, реакции и удаление видео
│   ├── Models/Models.cs           Классы пользователей, видео и реакций
│   ├── data/tubik.json            Данные приложения (создаётся при запуске)
│   └── wwwroot/videos/            Загруженные видеофайлы
├── tubik-client/                  Клиент на React и Vite
│   ├── src/App.jsx                Интерфейс и запросы к API
│   ├── src/main.jsx               Подключение React к странице
│   ├── src/App.css                Стили основного экрана
│   ├── src/index.css              Общие стили страницы
│   └── vite.config.js             Прокси для API и видео
└── README.md                      Инструкция по запуску и карта проекта
```

**Запуск API**

Открой первый терминал в папке проекта и выполни:

```powershell
cd Tubik.Api
dotnet run --urls http://localhost:5000
```

**Запуск сайта**

Открой второй терминал в папке проекта и выполни:

```powershell
cd tubik-client
npm install 
npm run dev

(Если выдает ошибку)
npm.cmd install
npm.cmd run dev
```
Открой адрес, который покажет Vite в терминале. Vite перенаправляет запросы /api и /videos к API на порту 5000.

**Тестовые аккаунты**

- Пользователь: user / user
- Администратор: admin / admin
  
Данные пользователей и видео API хранит в локальной папке Tubik.Api/data. Загруженные видео хранятся в Tubik.Api/wwwroot/videos.

Папки для данных и видео API создаёт при запуске автоматически. Файлы загруженных роликов хранятся на компьютере, где запущен API, и не отправляются в GitHub.
