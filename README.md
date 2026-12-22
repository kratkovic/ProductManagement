# ProductManagement – ASP.NET Core Web API

A layered **ASP.NET Core Web API** built with **.NET 10**, **Entity Framework Core**, and **SQL Server** for managing products and product categories.

## Tech Stack
* **Framework:** ASP.NET Core Web API (.NET 10)
* **ORM & Database:** Entity Framework Core 9 (`Microsoft.EntityFrameworkCore.SqlServer`), SQL Server (`SQLEXPRESS`), EF Core Migrations
* **API Documentation:** Swagger / OpenAPI (`Swashbuckle.AspNetCore`)

## Architecture & Project Structure
* **`Project.Service`** – Data access & business logic layer:
  * `Data/AppDbContext`: EF Core context with `Product` and `ProductCategory` entities, unique category name index, and relational constraints.
  * `Services`: `CategoryService` and `ProductService` (`ICategoryService`, `IProductService`) implementing search, filtering, dynamic sorting, and pagination (`QueryableExtensions`, `PagedResult<T>`).
  * `Migrations`: Initial EF Core database migration (`InitialCreate`).
* **`Project.WebAPI`** – Presentation & API layer:
  * `Controllers`: `CategoriesController` (`/api/categories`) and `ProductsController` (`/api/products`).
  * `Dtos`: Request/response DTOs and `PagedResultDto<T>` with DataAnnotations validation.
  * `Middleware`: `ExceptionHandlingMiddleware` handling `ConflictException` as `409 Conflict` `ProblemDetails`.

## API Endpoints

### Categories (`/api/categories`)
* `GET /api/categories` – List categories (supports `search`, `sortBy`, `page`, `pageSize`)
* `GET /api/categories/{id}` – Get category by ID
* `POST /api/categories` – Create a new category
* `PUT /api/categories/{id}` – Update a category
* `DELETE /api/categories/{id}` – Delete a category

### Products (`/api/products`)
* `GET /api/products` – List products (supports `categoryId`, `minPrice`, `maxPrice`, `isActive`, `inStock`, `sortBy`, `page`, `pageSize`)
* `GET /api/products/{id}` – Get product by ID
* `POST /api/products` – Create a new product
* `PUT /api/products/{id}` – Update a product
* `DELETE /api/products/{id}` – Delete a product

## Getting Started

### Prerequisites
* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* SQL Server (e.g., SQL Server Express)

### Setup & Run
1. Update the connection string in `Project.WebAPI/appsettings.json` if needed (default: `Server=localhost\SQLEXPRESS;Database=Products;Trusted_Connection=True;TrustServerCertificate=True`).
2. Apply EF Core migrations:
   ```bash
   dotnet ef database update --project Project.Service --startup-project Project.WebAPI
   ```
3. Run the API:
   ```bash
   dotnet run --project Project.WebAPI
   ```
4. Open Swagger UI in development mode at `https://localhost:7016/swagger` (or `http://localhost:5202/swagger`).
