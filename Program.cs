using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();   // "/" serves wwwroot/index.html
app.UseStaticFiles();    // serves the rest of wwwroot

// ===== 1) THE DATA: the 8 books, kept in memory =====
var books = new List<Book>
{
    new Book { Id = 1, Title = "Anne of Green Gables", Author = "L. M. Montgomery", Category = "Classic Fiction", Price = 180, Cover = "c1" },
    new Book { Id = 2, Title = "Dracula", Author = "Bram Stoker", Category = "Gothic Fiction", Price = 210, Cover = "c2" },
    new Book { Id = 3, Title = "Frankenstein", Author = "Mary Shelley", Category = "Gothic Fiction", Price = 195, Cover = "c3" },
    new Book { Id = 4, Title = "Wuthering Heights", Author = "Emily Bronte", Category = "Romance", Price = 175, Cover = "c4" },
    new Book { Id = 5, Title = "Emma", Author = "Jane Austen", Category = "Romance", Price = 190, Cover = "c5" },
    new Book { Id = 6, Title = "A Little Princess", Author = "Frances Hodgson Burnett", Category = "Fiction", Price = 160, Cover = "c6" },
    new Book { Id = 7, Title = "The Secret Garden", Author = "Frances Hodgson Burnett", Category = "Fantasy", Price = 185, Cover = "c1" },
    new Book { Id = 8, Title = "The Art of Thinking Clearly", Author = "Rolf Dobelli", Category = "Self-development", Price = 240, Cover = "c3" },
};

var ordersPath = Path.Combine(AppContext.BaseDirectory, "orders.json");
var fileLock = new object();

// ===== 2) THE ENDPOINTS =====
app.MapGet("/api/books", () => books);

app.MapGet("/api/orders", () => ReadOrders());

app.MapPost("/api/orders", (Order order) =>
{
    if (order.Items.Count == 0)
        return Results.BadRequest(new { error = "Order has no items" });

    lock (fileLock)
    {
        var orders = ReadOrders();
        order.Number = $"PF-{orders.Count + 1:D4}";
        orders.Add(order);
        File.WriteAllText(ordersPath, JsonSerializer.Serialize(orders, new JsonSerializerOptions { WriteIndented = true }));
    }

    return Results.Created($"/api/orders/{order.Number}", new { number = order.Number, saved = true });
});

app.Run();

// ===== 3) THE FILE: orders.json next to the running app =====
List<Order> ReadOrders()
{
    if (!File.Exists(ordersPath))
        return new List<Order>();

    try
    {
        return JsonSerializer.Deserialize<List<Order>>(File.ReadAllText(ordersPath)) ?? new List<Order>();
    }
    catch (JsonException)
    {
        return new List<Order>();
    }
}

// ===== The shape of the data =====
class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public string Cover { get; set; } = "";
}

class Order
{
    public string Number { get; set; } = "";
    public string Date { get; set; } = "";
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Delivery { get; set; } = "";
    public string Address { get; set; } = "";
    public string Payment { get; set; } = "";
    public List<OrderItem> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal Tax { get; set; }
    public decimal Shipping { get; set; }
    public decimal Total { get; set; }
}

class OrderItem
{
    public string Book { get; set; } = "";
    public decimal Price { get; set; }
    public int Qty { get; set; }
}
