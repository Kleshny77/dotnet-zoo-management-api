# Zoo Management API

**Русский** · [English](README.en.md)

## Описание проекта

Учебный REST API на .NET 8 для учёта животных и вольеров, регистрации переводов между вольерами, расписания кормления и статистики. Проект использует Clean Architecture и Domain-Driven Design.

## Требования

- .NET 8.0 SDK
- Любой современный веб-браузер

## Быстрый старт

1. Клонируйте репозиторий:
```bash
git clone https://github.com/Kleshny77/dotnet-zoo-management-api.git
cd dotnet-zoo-management-api
```

2. Восстановите зависимости:
```bash
dotnet restore
```

3. Запустите проект:
```bash
cd ZooManagement.WebAPI
dotnet run
```

4. Откройте Swagger UI в браузере:
```
http://localhost:5109/swagger/index.html
```

## Структура проекта

Проект разделен на четыре основных слоя согласно Clean Architecture:

- `ZooManagement.Domain`: Ядро системы
  - Сущности (Entities)
  - Объекты-значения (Value Objects)
  - Интерфейсы репозиториев
  - Доменные события
  - Исключения

- `ZooManagement.Application`: Слой приложения
  - Сервисы
  - DTO
  - Интерфейсы сервисов

- `ZooManagement.Infrastructure`: Слой инфраструктуры
  - Реализации репозиториев
  - In-memory хранилище
  - Диспетчер событий

- `ZooManagement.WebAPI`: Слой представления
  - REST API контроллеры
  - Конфигурация Swagger
  - Точка входа приложения

## API Endpoints

### Управление животными
- `POST /api/animals`: Добавление нового животного
- `DELETE /api/animals/{id}`: Удаление животного
- `GET /api/animals`: Получение списка животных
- `GET /api/animals/{id}`: Получение информации о животном
- `POST /api/animals/{id}/transfer`: Перемещение животного между вольерами

### Управление вольерами
- `POST /api/enclosures`: Добавление нового вольера
- `DELETE /api/enclosures/{id}`: Удаление вольера
- `GET /api/enclosures`: Получение списка вольеров
- `GET /api/enclosures/{id}`: Получение информации о вольере

### Управление расписанием кормления
- `POST /api/feedingschedules`: Добавление нового расписания
- `GET /api/feedingschedules`: Получение всех расписаний
- `GET /api/feedingschedules/{id}`: Получение расписания по ID
- `GET /api/feedingschedules/animal/{animalId}`: Получение расписаний для животного
- `PUT /api/feedingschedules/{id}`: Изменение расписания
- `POST /api/feedingschedules/{id}/complete`: Отметка расписания как выполненного
- `DELETE /api/feedingschedules/{id}`: Удаление расписания

### Статистика
- `GET /api/statistics`: Получение статистики зоопарка

## Архитектурные особенности

### Clean Architecture
- Строгое разделение на слои
- Зависимости направлены внутрь
- Изоляция бизнес-логики
- Зависимости через интерфейсы

### Domain-Driven Design
- Богатая доменная модель
- Value Objects для инкапсуляции бизнес-правил
- Доменные события
- Репозитории для доступа к данным

## Хранение данных

В текущей реализации используется in-memory хранилище на базе `ConcurrentDictionary<Guid, T>`. Это позволяет:
- Быстро тестировать API
- Не требовать внешних зависимостей
- Легко заменить на реальную базу данных в будущем

## Тестирование

Все API endpoints можно тестировать через Swagger UI, который доступен по адресу:
```
http://localhost:5109/swagger/index.html
```

## Дополнительная информация

- Все бизнес-правила инкапсулированы в доменных сущностях
- Используются Value Objects для валидации данных
- Реализована обработка ошибок через доменные исключения
- Поддерживается асинхронное выполнение операций
- Используется потокобезопасное хранилище данных
