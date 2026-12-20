# MindQuest API

**MindQuest** — цифровая платформа для самопознания и развития полезных психологических навыков (самооценка, мотивация, управление эмоциями, стресс, прокрастинация, коммуникация).  
Проект представляет собой REST API для прохождения психологических тестов, расчёта результата с интерпретацией и хранения истории прохождений в личном кабинете.

## Содержание

- [Возможности](#возможности)
- [Стек](#стек)
- [Реализованные эндпоинты](#реализованные-эндпоинты)
- [Демонстрация работы](#демонстрация-работы)
- [Как считается результат](#как-считается-результат)
- [Структура проекта](#структура-проекта)
- [Запуск](#запуск)
- [Примеры API](#примеры-api)

## Возможности

- Регистрация и вход пользователя (ASP.NET Core Identity + JWT)
- Получение списка доступных тестов из базы данных
- Получение отдельного теста с вопросами и вариантами ответов (без раскрытия баллов)
- Приём ответов пользователя, проверка полноты, расчёт итогового балла
- Подбор интерпретации и рекомендации по диапазону баллов
- Сохранение прохождения в БД (SQLite + EF Core)
- История прохождений текущего пользователя в личном кабинете
- Встроенная HTML-страница для проверки полного сценария в браузере

## Стек

- **C# / ASP.NET Core Web API** (.NET 9)
- **Entity Framework Core 9** + **SQLite** (`mindquest.db`)
- **ASP.NET Core Identity** + **JWT Bearer**
- Встроенная HTML/JS страница (`wwwroot/index.html`)

## Реализованные эндпоинты

| Метод | Маршрут | Доступ | Описание |
|---|---|---|---|
| `POST` | `/auth/register` | Анонимно | Регистрация (`login`, `password`) |
| `POST` | `/auth/login` | Анонимно | Логин, возвращает JWT (`token`) |
| `GET` | `/users/me` | JWT | Профиль текущего пользователя |
| `GET` | `/tests` | JWT | Список доступных тестов |
| `GET` | `/tests/{id}` | JWT | Тест: вопросы и варианты ответов (без `score`) |
| `POST` | `/tests/{id}/attempts` | JWT | Приём ответов, расчёт балла и интерпретации, сохранение |
| `GET` | `/users/me/attempts` | JWT | История прохождений текущего пользователя |
| `GET` | `/` | Анонимно | Веб-страница для прохождения теста и истории |

Защищённые запросы требуют заголовок:

```http
Authorization: Bearer <JWT>
```

## Демонстрация работы

### 1. Главная страница и вход

<img width="919" height="760" alt="Главная страница и вход" src="https://github.com/user-attachments/assets/96c3b07e-eaa6-4e1b-91c4-6c831dcdcae8" />

### 2. Загруженный тест

<img width="921" height="922" alt="Загруженный тест" src="https://github.com/user-attachments/assets/b163dfad-08eb-40bf-a47d-3225428b8468" />

### 3. Результат прохождения: балл и интерпретация

<img width="850" height="956" alt="Результат прохождения" src="https://github.com/user-attachments/assets/a8a1fcd8-d632-4c79-90d0-b72bedf3c26d" />

### 4. История прохождений в личном кабинете

<img width="727" height="390" alt="История прохождений" src="https://github.com/user-attachments/assets/3a857082-765b-480c-92f2-6cd0798110ac" />

### 5. Проверка API через MindQuest.http

<img width="449" height="619" alt="Проверка API" src="https://github.com/user-attachments/assets/3bc04406-d2f8-4ef6-b41a-e4ea1d5c3a4d" />

### 6. Хранение тестов и результатов в SQLite

<img width="1588" height="682" alt="Таблицы SQLite" src="https://github.com/user-attachments/assets/6f035323-cb4d-4898-a988-a880d6a38e1b" />

## Как считается результат

1. Проверяется, что пользователь ответил на **все** вопросы теста, без дублей и чужих `questionId`/`optionId`.
2. Баллы выбранных вариантов суммируются в `TotalScore`.
3. `MaxScore` берётся из теста (или считается по максимумам вариантов).
4. По диапазону `MinScore..MaxScore` подбирается `Interpretation`: `Title`, `Description`, `Recommendation`.
5. Попытка сохраняется в таблицу `TestResults` (`UserId`, `TestId`, `TotalScore`, `MaxScore`, интерпретация, `AnswersJson`, `CompletedAt`).

## Структура проекта

```text
MindQuest/
├── Controllers/
│   ├── AuthController.cs          # регистрация и логин (JWT)
│   ├── UsersController.cs         # /users/me и /users/me/attempts
│   ├── TestsController.cs         # GET /tests и GET /tests/{id}
│   ├── TestAttemptsController.cs  # POST /tests/{id}/attempts
│   └── UiController.cs            # отдача HTML-страницы
├── Data/
│   └── ApplicationDbContext.cs    # контекст EF Core
├── DTOs/
│   ├── TestDtos.cs                # DTO авторизации и тестов
│   └── TestAttemptDtos.cs         # DTO попыток
├── Migrations/                    # миграции EF Core
├── Models/
│   ├── Test.cs                    # Test, Question, AnswerOption, Interpretation
│   └── TestResult.cs              # сохранённое прохождение
├── Properties/
│   └── launchSettings.json
├── wwwroot/
│   └── index.html                 # страница для проверки в браузере
├── Program.cs                     # DI, JWT, миграции, сид теста
├── appsettings.json
├── MindQuest.http                 # примеры HTTP-запросов
└── README.md
```

## Запуск

### Требования

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 или VS Code / Rider

### Шаги

1. Клонируйте репозиторий:

```bash
git clone https://github.com/<ваш-логин>/MindQuest.git
cd MindQuest
```

2. Проверьте `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=mindquest.db"
  },
  "JwtSettings": {
    "SigningKey": "ваш-секретный-ключ-минимум-32-символа",
    "Issuer": "MindQuestApi",
    "Audience": "MindQuestClient"
  }
}
```

3. Запустите проект:

```bash
dotnet run
```

При старте `Program.cs` автоматически:
- применяет миграции (`db.Database.Migrate()`);
- создаёт тестовый набор **«Шкала стресса»**, если таблица `Tests` пуста.

Приложение поднимается по адресу:

```text
http://localhost:5139
```

### Быстрая проверка в браузере

Откройте `http://localhost:5139/`:
1. «Зарегистрироваться» (`testuser` / `Password123`), затем «Войти».
2. ID теста `1` → «Загрузить тест».
3. Выбрать варианты → «Отправить ответы».
4. Увидеть итоговый балл, интерпретацию и рекомендацию.
5. Нажать «Обновить историю» — появится сохранённое прохождение.

## Примеры API

<details>
<summary>Логин и получение токена</summary>

```http
POST http://localhost:5139/auth/login
Content-Type: application/json

{
  "login": "testuser",
  "password": "Password123"
}
```

Ответ:

```json
{
  "token": "eyJhbGciOiJIUzI1NiIs..."
}
```

</details>

<details>
<summary>Список тестов и детали теста</summary>

```http
GET http://localhost:5139/tests
Authorization: Bearer <token>
```

```http
GET http://localhost:5139/tests/1
Authorization: Bearer <token>
```

Фрагмент ответа:

```json
{
  "id": 1,
  "title": "Шкала стресса",
  "description": "Оценка уровня стресса за последние 2 недели",
  "maxScore": 6,
  "questions": [
    {
      "id": 1,
      "text": "Как часто вы чувствовали напряжение?",
      "order": 1,
      "options": [
        { "id": 1, "text": "Никогда" },
        { "id": 2, "text": "Иногда" },
        { "id": 3, "text": "Часто" },
        { "id": 4, "text": "Почти всегда" }
      ]
    }
  ]
}
```

</details>

<details>
<summary>Прохождение теста и результат</summary>

```http
POST http://localhost:5139/tests/1/attempts
Authorization: Bearer <token>
Content-Type: application/json

{
  "answers": [
    { "questionId": 1, "optionId": 3 },
    { "questionId": 2, "optionId": 7 }
  ]
}
```

Ответ:

```json
{
  "attemptId": 1,
  "testId": 1,
  "testTitle": "Шкала стресса",
  "totalScore": 4,
  "maxScore": 6,
  "interpretationTitle": "Умеренный стресс",
  "interpretationDescription": "Стоит обратить внимание на отдых.",
  "interpretationRecommendation": "Попробуйте дыхательные практики.",
  "completedAt": "2026-12-20T10:00:00Z"
}
```

</details>

<details>
<summary>История прохождений</summary>

```http
GET http://localhost:5139/users/me/attempts
Authorization: Bearer <token>
```

Ответ:

```json
[
  {
    "attemptId": 1,
    "testId": 1,
    "testTitle": "Шкала стресса",
    "totalScore": 4,
    "maxScore": 6,
    "interpretationTitle": "Умеренный стресс",
    "completedAt": "2026-12-20T10:00:00Z"
  }
]
```

</details>





