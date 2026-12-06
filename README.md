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

## Учётные записи при инициализации

Логины и пароли администратора, пользователя и поставщика не хранятся в исходном коде. При первом запуске они читаются из секции `SeedAccounts`, которую нужно задать через user-secrets (для разработки) или переменные окружения (для публикации).

Настройка через user-secrets:

```
dotnet user-secrets set "SeedAccounts:AdminEmail" "admin@example.com" --project TechRent\TechRent.csproj
dotnet user-secrets set "SeedAccounts:AdminPassword" "ваш-пароль" --project TechRent\TechRent.csproj
dotnet user-secrets set "SeedAccounts:UserEmail" "user@example.com" --project TechRent\TechRent.csproj
dotnet user-secrets set "SeedAccounts:UserPassword" "ваш-пароль" --project TechRent\TechRent.csproj
dotnet user-secrets set "SeedAccounts:SupplierEmail" "supplier@example.com" --project TechRent\TechRent.csproj
dotnet user-secrets set "SeedAccounts:SupplierPassword" "ваш-пароль" --project TechRent\TechRent.csproj
```

Те же значения можно передать переменными окружения: `SeedAccounts__AdminEmail`, `SeedAccounts__AdminPassword` и т.д.

Если учётная запись уже существует, инициализация обновит её email и пароль на указанные значения, не удаляя базу и связанные данные. Если пароль не задан, при создании новой учётной записи он будет сгенерирован и выведен в консоль один раз.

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
