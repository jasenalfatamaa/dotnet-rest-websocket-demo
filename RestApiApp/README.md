# RestApiApp (REST API)

This application demonstrates product data management using **ASP.NET Core Minimal APIs**.

## Key Features
- **Minimal API**: Uses modern .NET syntax for a lightweight and fast implementation.
- **In-Memory Data**: Utilizes an in-memory list for database simulation (suitable for demos).
- **Swagger Documentation**: Automatically generated interactive documentation for API testing.

## Key Code Explanation (`Program.cs`)
- `app.MapGet("/products", ...)`: Endpoint to retrieve the list of all products.
- `app.MapPost("/products", ...)`: Endpoint to add a new product with automatic ID validation.
- `app.UseSwagger()`: Enables the Swagger UI, accessible via browser at **http://localhost:5000/swagger** for visual API testing.

## How to Run
```bash
dotnet run --urls=http://localhost:5000
```

## How to Test (Separate Terminal)
- **Get All Products**: 
  ```bash
  curl http://localhost:5000/products
  ```
- **Add Product (POST)**: 
  ```bash
  curl -X POST http://localhost:5000/products \
       -H "Content-Type: application/json" \
       -d '{"name": "Monitor", "price": 250, "stock": 10}'
  ```
- **Get Single Product (GET)**:
  ```bash
  curl http://localhost:5000/products/4
  ```
- **Update Product (PUT)**:
  ```bash
  curl -X PUT http://localhost:5000/products/4 \
       -H "Content-Type: application/json" \
       -d '{"name": "UltraWide Monitor", "price": 300, "stock": 5}'
  ```
- **Delete Product (DELETE)**:
  ```bash
  curl -X DELETE http://localhost:5000/products/4
  ```
- **Verify Delete**:
  ```bash
  curl -i http://localhost:5000/products/4
  ```

### Advanced Testing (via .http file)
If you are using **Visual Studio Code** (with REST Client extension) or **Visual Studio**, you can use the **[RestApiApp.http](./RestApiApp.http)** file to run all tests directly from the editor. This file is pre-configured with all GET, POST, PUT, and DELETE requests.

## Best Practices
1. **Modern .NET Syntax**: Implementation using Minimal APIs and top-level statements.
2. **Error Handling**: Proper use of HTTP status codes (`NotFound`, `Created`, `NoContent`).
3. **Deployment Ready**: Configured to run on Linux using the Kestrel web server.
