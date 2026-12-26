// Sunny Shop: a tiny backend. It serves the web page and answers API requests.
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();   // visiting "/" serves wwwroot/index.html
app.UseStaticFiles();    // serves the HTML, CSS and JavaScript files in wwwroot

var products = new List<Product>
{
    new(1, "Umbrella", 18.50m),
    new(2, "Sunglasses", 24.00m),
    new(3, "Water bottle", 9.99m),
};

app.MapGet("/api/products", () => products);

app.MapPost("/api/orders", (OrderRequest order) =>
{
    var product = products.FirstOrDefault(p => p.Id == order.ProductId);
    if (product is null) return Results.BadRequest("No such product");
    var total = product.Price * order.Quantity;
    return Results.Created($"/api/orders/1001", new { OrderId = 1001, product.Name, order.Quantity, Total = total });
});

app.Run("http://localhost:5080");

record Product(int Id, string Name, decimal Price);
record OrderRequest(int ProductId, int Quantity);
