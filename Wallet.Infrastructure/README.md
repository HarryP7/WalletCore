
## Генерация миграции
в корне проекта:
> `dotnet ef migrations add Init-DB --project Wallet.Infrastructure --startup-project WalletCore.WebApi --context WalletDbContext`

## Применение миграции к PostgreSQL
> `dotnet ef database update --project Wallet.Infrastructure --startup-project WalletCore.WebApi --context WalletDbContext`
