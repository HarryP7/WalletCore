
## Генерация миграции
в корне проекта:
> `dotnet ef migrations add Init-DB --project WalletCore.Infrastructure --startup-project WalletCore.Api --context WalletDbContext`

## Применение миграции к PostgreSQL
> `dotnet ef database update --project WalletCore.Infrastructure --startup-project WalletCore.Api --context WalletDbContext`
