# NusaMart API

A REST API for NusaMart POS operations built with ASP.NET Core and Entity Framework Core (SQL Server).

## Run

Start the API from the project directory:

```bash
dotnet run
```

By default, the server listens on `http://0.0.0.0:5142`.

## Installation

1. Install the .NET 11 SDK and SQL Server.
2. Restore dependencies:

   ```bash
   dotnet restore
   ```

3. Update `ConnectionStrings:DefaultConnection` in `appsettings.json` to match your SQL Server instance and `nusamart` database (See [NusaMart Database](https://github.com/mahendra-febrian/nusamart-database)).

## Usage

All JSON request and response fields use `snake_case`. Every endpoint requires authentication except `POST /auth/login`.

Pass the token from login in the `Authentication` header (tokens are stored in memory and expire after 8 hours):

```http
Authentication: Bearer <token>
```

### Endpoints

| Method | Route | Description |
| :--- | :--- | :--- |
| `POST` | `/auth/login` | Log in with `email`, `password`, and optional `branch_id` to receive a bearer token. |
| `POST` | `/auth/logout` | Revoke the current bearer token. |
| `GET` | `/categories` | List all product categories. |
| `GET` | `/products` | List products with optional `search`, `category_id`, `page` (default `1`), and `size` (default `10`). |
| `GET` | `/products/{sku}` | Get product details by SKU. |
| `POST` | `/sales` | Create a sale (`Cashier` role required). Supports `CASH`, `QRIS`, or `DEBIT`, optional `member_phone`, and `redeem_points` (100 points = Rp10.000 discount; members earn 1 point per Rp10.000 spent). |
| `GET` | `/sales` | List the current user's sales for a date (`date=YYYY-MM-DD`, defaults to today UTC). |
| `GET` | `/sales/{invoice_no}` | Get full sale details by invoice number. |

This project will not be finished, so feel free to customize and extend it further (for example, adding a new endpoint or fixing bug).
