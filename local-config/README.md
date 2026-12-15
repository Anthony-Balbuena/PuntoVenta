# Local database credentials

Use .NET User Secrets for local development. The secret store lives outside the repository; never commit connection strings or passwords.

1. Initialize the Web project's secret store once:

   ```bash
   dotnet user-secrets init --project PuntoVenta.Web
   ```

2. After confirming which SQL Server instance the group will use, set its connection string locally:

   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your-confirmed-connection-string>" --project PuntoVenta.Web
   ```

The Web project loads User Secrets automatically in the Development environment. For other environments, provide `ConnectionStrings__DefaultConnection` as an environment variable. No real server name, account, or password is included in this repository.

For Windows development, prefer integrated authentication where the SQL Server setup supports it. If SQL authentication is necessary, use a dedicated account with only the permissions required by the application and migrations; do not use `sa`.
