# Initial Generator Prompt

> Write a deliberately bad `OrderController.cs` for an ASP.NET Core 10 Minimal API / Controller (~300 lines).
> 
> Requirements:
> 1. One giant `POST /api/orders` endpoint that handles validation, business logic, EF Core database operations, inventory check, payment calculation, and HTTP response formatting inline.
> 2. Include 4 empty `catch { }` blocks swallowing exceptions silently.
> 3. Use synchronous EF Core calls (`.ToList()`, `.FirstOrDefault()`, `.SaveChanges()`) inside an async action.
> 4. Return untyped `object` or generic `IActionResult` responses.
> 5. Zero unit or integration tests.
> 6. Introduce at least 2 subtle bugs:
>    - Off-by-one error in stock reservation/discount tier calculation.
>    - Null dereference bug on optional shipping address/customer fields.