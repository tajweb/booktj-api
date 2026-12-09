using Dapper;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var cs = builder.Configuration.GetConnectionString("BooksDb");
var app = builder.Build();

app.MapGet("/books", async () =>
{
    using var conn = new NpgsqlConnection(cs);
    return await conn.QueryAsync<Book>(
        "SELECT id, title, author, price FROM books ORDER BY id");
});

app.Run();

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public decimal Price { get; set; }
}
