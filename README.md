# RentSport (TechRent)

Веб-приложение для аренды спортивного инвентаря на ASP.NET Core MVC (.NET 8), Entity Framework Core и MS SQL Server.

## Требования

- .NET SDK 8.0
- SQL Server Express (или другая редакция SQL Server) с включённой Windows-аутентификацией
- Браузер

## Запуск

1. Проверить строку подключения в `TechRent/appsettings.json`:

   ```
   Server=.\SQLEXPRESS;Database=RentSport;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true
   ```

2. Собрать и запустить проект:

   ```
   dotnet build TechRent\TechRent.csproj
   dotnet run --project TechRent\TechRent.csproj
   ```

3. Открыть http://localhost:5058

При первом запуске миграции применяются автоматически: создаётся база данных `RentSport`, роли, учётные записи и демонстрационный спортивный инвентарь.

## Тестовые учётные записи

| Роль | Email | Пароль |
|------|-------|--------|
| Администратор | admin@rentoffice.com | Admin123! |
| Пользователь | user@rentoffice.com | User123! |
| Поставщик | supplier@rentoffice.com | Supplier123! |

## Сброс базы данных

Остановить приложение и выполнить в SQL Server:

```sql
ALTER DATABASE [RentSport] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
DROP DATABASE [RentSport];
```

При следующем запуске база будет создана и заполнена заново.

## Миграции

При изменении моделей:

```
dotnet tool install --global dotnet-ef --version 8.0.14
dotnet ef migrations add <ИмяМиграции> --project TechRent\TechRent.csproj
```
