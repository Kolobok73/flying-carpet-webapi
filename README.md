# Flying Carpet WebAPI

Курсовой проект — REST API для туристического агентства «Ковёр-самолёт». Сервис учитывает агентства, туры, клиентов, сотрудников, поставки, продажи, зарплаты и историю должностей.

## Стек

- **.NET / C#** — ASP.NET Core Web API
- **Entity Framework Core** — слой работы с БД
- **JWT** — авторизация (через `AuthOptions`)
- **xUnit / MSTest** — юнит-тесты на каждый слой

## Архитектура

Многослойный solution из 6 проектов:

```
MagicCarpetDataModels       — интерфейсы моделей (IClientModel, ITourModel, …)
MagicCarpetContracts        — контракты BLL/DAL, BindingModels, ViewModels, SearchModels
MagicCarpetBusinessLogic    — бизнес-логика (валидация, оркестрация)
MagicCarpetDatabase         — DAL: DbContext + реализации Storage-контрактов
MagicCarpetWebApi           — REST-контроллеры, адаптеры, JWT
MagicCarpetTests            — юнит-тесты (5 наборов: DataModel, StoragesContracts,
                              BusinessLogicContracts, WebApiAdapter, WebApiControllers)
```

## Что реализовано

CRUD и сценарии через 9 контроллеров:

- `AgencyController` — агентства
- `ToursController` — туры
- `ClientsController` — клиенты
- `EmployeesController` — сотрудники
- `PostsController` / `PostHistoryController` — должности и их история
- `SalaryController` — зарплаты
- `SuppliesController` — поставки
- `SalesController` — продажи

## Запуск

Требуется .NET SDK 8.0+.

```powershell
dotnet restore
dotnet build
dotnet test                                          # прогон всех тестов
dotnet run --project MagicCarpetWebApi               # API стартует на https://localhost:****
```

После старта — Swagger UI на `https://localhost:****/swagger`.

## Особенности

Это один из немногих учебных .NET-проектов, где сразу есть **полноценные юнит-тесты на каждый слой** — от моделей данных до контроллеров.
