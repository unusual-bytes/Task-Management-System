# Task Management API

ASP.NET Core Web API проект за курсова работа на тема Task Management система.

<img width="1191" height="1010" alt="test" src="https://github.com/user-attachments/assets/37bd8573-e2c0-4ead-b858-44bddf04be87" />

## Структура

- `TaskManagement.Domain` - domain entities и repository / unit of work интерфейси.
- `TaskManagement.Application` - CQRS command/query модели, handlers, DTO модели и mapping.
- `TaskManagement.Infrastructure` - EF Core `DbContext`, repositories, Unit of Work и migrations.
- `TaskManagementAPI` - Web API controllers, request DTOs, validators, JWT, Swagger и middleware.
- `TaskManagement.Application.Tests` - unit тестове за Application слоя.

## Таблици

- `Users` - Id, Username, Email, PasswordHash.
- `Projects` - Id, Name, Description, OwnerId, CreatedAt.
- `TaskItems` - Id, Title, Description, DueDate, ProjectId, StatusId, AssignedUserId, CreatedAt.
- `Comments` - Id, Content, TaskItemId, UserId, CreatedAt.
- `Statuses` - Id, Name.

## Стартиране

1. Connection string - `TaskManagementAPI/appsettings.json`.
2.

```bash
dotnet build
```

3.

```bash
dotnet tool restore
dotnet tool run dotnet-ef database update --project TaskManagement.Infrastructure --startup-project TaskManagementAPI
```

4.

```bash
dotnet run --project TaskManagementAPI
```

`/swagger` в Development средата.

## Тестове

В проекта има и Unit тестове (xUnit framework)

```bash
dotnet test
```
