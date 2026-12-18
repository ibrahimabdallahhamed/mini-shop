# Mini Shop (ASP.NET Core MVC)

A lightweight ASP.NET Core MVC demo application for browsing products, filtering them by category, and viewing individual product details using an in-memory data list.

## Project Structure

- `Models/Product.cs` — Defines the `Product` entity (`Id`, `Name`, `Price`, `Description`, `Category`) with safe default empty strings for text fields.
- `Controllers/ProductsController.cs` — Holds a hardcoded `List<Product>` (5 sample items) and exposes `Index` and `Details` actions.
- `Views/Products/Index.cshtml` — Renders the product catalog (`List<Product>`), a `GET` search form (`name="search"`), an empty-state message when `Model.Count == 0`, and links to each product's details page via Tag Helpers (`asp-action="Details" asp-route-id="@product.Id"`).
- `Views/Products/Details.cshtml` — Renders a single `Product` (`Name`, formatted `Price`, `Description`, and `Category`) and sets `ViewData["Title"]` to the product name.

## How It Works

### 1. Model (`Product.cs`)
Represents each item in the store with:
- `Id` (`int`)
- `Name` (`string`, initialized to `string.Empty`)
- `Price` (`decimal`)
- `Description` (`string`, initialized to `string.Empty`)
- `Category` (`string`, initialized to `string.Empty`)

### 2. Controller & Routing (`ProductsController.cs`)
- **`GET /Products` (`Index(string? search)`)**: If `search` is provided, filters `Products` using `FindAll` with case-insensitive matching on `Category` (`StringComparison.OrdinalIgnoreCase`), then passes the list to `Index.cshtml`.
- **`GET /Products/Details/{id}` (`Details(int id)`)**: Looks up the matching product by `Id` with `Products.Find(...)` and passes it to `Details.cshtml`.

### 3. Views (`Index.cshtml` & `Details.cshtml`)
- **`Index.cshtml`**: Submits a `GET` form with the `search` query parameter, checks `Model.Count == 0`, and loops over products to display their name (linked to `Details`) and currency-formatted price (`Price.ToString("C")`).
- **`Details.cshtml`**: Displays full details for the selected product and formats the price using `"C"`.

## Notes & Known Limitations

- **In-memory data only**: Products are stored inside `ProductsController` as a list, so changes are not persisted to a database.
- **Null/missing product handling**: `Details(int id)` can return `null` if no product matches `id`, which would cause a `NullReferenceException` in `Details.cshtml` (`Model.Name`). Similarly, `Index.cshtml` assumes `Model` is non-null.
- **Search scope**: The `search` box filters by `Category` (not `Name` or `Description`).
```[cite: 1, 2, 3, 4]
