# Аптека — ASP.NET Core MVC

![Build Status](https://github.com/YOUR_USERNAME/Laba4/actions/workflows/build.yml/badge.svg)

Веб-приложение для учёта лекарственных препаратов аптеки, разработанное на **ASP.NET Core MVC** с использованием **Entity Framework Core** и базы данных **MySQL**.

---

## Предметная область

База данных **Pharmacy** содержит 5 таблиц:

| Таблица | Описание |
|---|---|
| `Categories` | Категории препаратов (Антибиотики, Анальгетики и т.д.) |
| `Manufacturers` | Производители препаратов (название, страна, адрес) |
| `Medicines` | Лекарственные препараты (наименование, дозировка, цена, срок годности, рецепт) |
| `Stocks` | Складские остатки (препарат, количество, дата поступления) |
| `Sales` | Продажи (дата, чек, препарат, количество, сумма, фармацевт) |

### Связи между таблицами

```
Category     1 ──── N  Medicine
Manufacturer 1 ──── N  Medicine
Medicine     1 ──── N  Stock
Medicine     1 ──── N  Sale
```

---

## Функциональность

### Основные разделы
- **Лекарства** — полный каталог с категорией и производителем
- **Категории** — справочник категорий препаратов
- **Производители** — справочник производителей
- **Склад** — остатки на складе
- **Продажи** — журнал продаж

### Дополнительные функции
- **Истекающий срок годности** — список препаратов, срок которых истекает в течение 30 дней (с цветовой индикацией)
- **Аналоги препарата** — поиск аналогов по категории
- **Отчёт по выручке** — фильтрация продаж по дате с подсчётом итоговой суммы

---

## Технологии

- **ASP.NET Core MVC** (.NET 8)
- **Entity Framework Core 9** (Code First, миграции)
- **Pomelo.EntityFrameworkCore.MySql** — провайдер для MySQL
- **MySQL** — база данных
- **Bootstrap 5** — UI
- **xUnit** — тесты контроллеров и моделей
- **EF Core InMemory** — изолированная БД для тестов
- **GitHub Actions** — CI: сборка под linux-x64 и win-x64, тесты на push в master

---

## Запуск проекта

### Требования
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- MySQL Server (локальный или удалённый)
- [dotnet-ef](https://learn.microsoft.com/en-us/ef/core/cli/dotnet): `dotnet tool install --global dotnet-ef`

### 1. Клонирование

```bash
git clone https://github.com/YOUR_USERNAME/Laba4.git
cd Laba4
```

### 2. Настройка строки подключения

Откройте `Laba4/appsettings.json` и укажите параметры подключения к вашему MySQL-серверу:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=Pharmacy;User=root;Password=YOUR_PASSWORD;Allow User Variables=true;AllowPublicKeyRetrieval=True;"
  }
}
```

### 3. Применение миграций (создание БД)

```bash
cd Laba4
dotnet ef database update
```

База данных `Pharmacy` будет создана автоматически со всеми таблицами.

### 4. Запуск

```bash
dotnet run
```

Приложение откроется по адресу `https://localhost:5001`.  
При первом запросе база данных автоматически заполняется тестовыми данными через middleware-инициализатор.

---

## Запуск тестов

```bash
cd Laba4
dotnet test Laba4.Tests/Laba4.Tests.csproj
```

37 тестов покрывают контроллеры (`Medicines`, `Sales`, `Categories`, `Manufacturers`, `Stock`) и инициализатор БД (`DbInitializer`).

---

## Структура проекта

```
Laba4/
├── Controllers/
│   ├── CategoriesController.cs
│   ├── ManufacturersController.cs
│   ├── MedicinesController.cs      # Index, Expiring, Analogs
│   ├── SalesController.cs          # Index, Revenue
│   └── StockController.cs
├── Middleware/
│   └── DbInitializerMiddleware.cs  # Инициализация БД тестовыми данными
├── Migrations/                     # EF Core миграции
├── Models/
│   ├── Category.cs
│   ├── Manufacturer.cs
│   ├── Medicine.cs
│   ├── Sale.cs
│   ├── Stock.cs
│   ├── PharmacyContext.cs          # DbContext
│   └── DbInitializer.cs            # Заполнение тестовыми данными
├── Views/
│   ├── Categories/
│   ├── Manufacturers/
│   ├── Medicines/                  # Index, Expiring, Analogs
│   ├── Sales/                      # Index, Revenue
│   ├── Stock/
│   └── Shared/
├── appsettings.json
└── Program.cs
Laba4.Tests/
├── Controllers/
│   ├── MedicinesControllerTests.cs
│   ├── SalesControllerTests.cs
│   └── OtherControllerTests.cs
├── Models/
│   └── DbInitializerTests.cs
└── TestDbContextFactory.cs
.github/
└── workflows/
    └── build.yml                   # CI: build linux-x64, win-x64 + tests on master
```

---

## Кэширование

Страницы списков (`Index`) кэшируются на стороне клиента с помощью атрибута `[ResponseCache(CacheProfileName = "Default")]`.  
Длительность кэша: **244 секунды** (формула: 2·N + 240, где N = 2 — номер варианта).

---

## CI/CD

Workflow [`.github/workflows/build.yml`](.github/workflows/build.yml) выполняется при **любом push** в любую ветку:

| Job | Платформа | Триггер |
|---|---|---|
| `Build (linux-x64)` | `ubuntu-latest` | любой push |
| `Build (win-x64)` | `windows-latest` | любой push |
| `Run Tests` | `ubuntu-latest` | только push в `master`/`main` |
