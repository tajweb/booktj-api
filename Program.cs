using Dapper;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var cs = builder.Configuration.GetConnectionString("BooksDb");
var app = builder.Build();

app.MapGet("/books", async () =>
{
    using var conn = new NpgsqlConnection(cs);
    return await conn.QueryAsync<Book>(
        "SELECT id, title, author, price FROM bookss ORDER BY price");
});

app.MapGet("/books/{id:int}", async (int id) =>
{
    using var conn = new NpgsqlConnection(cs);
    var book = await conn.QuerySingleOrDefaultAsync<Book>(
        "SELECT id, title, author, price FROM books WHERE id = @Id", new { Id = id });
    return book is null ? Results.NotFound() : Results.Ok(book);
});

app.MapGet("/books/count", async () =>
{
    using var conn = new NpgsqlConnection(cs);
    return await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM books");
});
 
app.Run();

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public decimal Price { get; set; }
}
