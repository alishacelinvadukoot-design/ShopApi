# ShopApi

ADO.NET data service with caching, built with ASP.NET Core 8 and SQL Server.

## Run
1. Install the .NET 8 SDK and SQL Server (LocalDB or Express).
2. Run `Database/setup.sql` once (SSMS or `sqlcmd`).
3. Check the connection string in `appsettings.json`.
4. `dotnet run --urls http://localhost:5000`

## Endpoints
| Method | URL | Purpose |
|---|---|---|
| GET | /api/products | List products (DataSet, cached) |
| GET | /api/products/{id} | One product |
| POST | /api/products | Add |
| PUT | /api/products/{id} | Update |
| DELETE | /api/products/{id} | Delete |
| POST | /api/orders | Place order (transaction) |

Bodies: product `{"name":"Mug","price":150,"stock":20}`, order `{"productId":1,"quantity":2}`.

Cache expiry: `Cache:ProductsExpirySeconds` in `appsettings.json`.
