using RestApiApp.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// In-memory data store for demonstration
var products = new List<Product>
{
    new Product { Id = 1, Name = "Laptop", Price = 1200.00m, Stock = 10 },
    new Product { Id = 2, Name = "Mouse", Price = 25.50m, Stock = 50 },
    new Product { Id = 3, Name = "Keyboard", Price = 75.00m, Stock = 30 }
};

// GET /products - List all products
app.MapGet("/products", () => TypedResults.Ok(products))
    .WithName("GetProducts")
    .WithOpenApi();

// GET /products/{id} - Get product by ID
app.MapGet("/products/{id}", (int id) => 
{
    var product = products.FirstOrDefault(p => p.Id == id);
    return product is not null ? Results.Ok(product) : Results.NotFound();
})
    .WithName("GetProductById")
    .WithOpenApi();

// POST /products - Create a new product
app.MapPost("/products", (Product product) => 
{
    product.Id = products.Count > 0 ? products.Max(p => p.Id) + 1 : 1;
    products.Add(product);
    return Results.Created($"/products/{product.Id}", product);
})
    .WithName("CreateProduct")
    .WithOpenApi();

// PUT /products/{id} - Update a product
app.MapPut("/products/{id}", (int id, Product updatedProduct) => 
{
    var index = products.FindIndex(p => p.Id == id);
    if (index == -1) return Results.NotFound();
    
    updatedProduct.Id = id;
    products[index] = updatedProduct;
    return Results.NoContent();
})
    .WithName("UpdateProduct")
    .WithOpenApi();

// DELETE /products/{id} - Delete a product
app.MapDelete("/products/{id}", (int id) => 
{
    var product = products.FirstOrDefault(p => p.Id == id);
    if (product is null) return Results.NotFound();
    
    products.Remove(product);
    return Results.NoContent();
})
    .WithName("DeleteProduct")
    .WithOpenApi();

app.Run();
