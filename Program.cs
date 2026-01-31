using ZarzadzanieApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSingleton<WarehouseService>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();

public class WarehouseService
{
    public List<Item> Items { get; set; } = new()
    {
        new Item { Id = 1, Name = "Mysz Bezprzewodowa", Quantity = 10 },
        new Item { Id = 2, Name = "Klawiatura Bezprzewodowa", Quantity = 5 },
        new Item { Id = 3, Name = "Sluchawki z Mikrofonem", Quantity = 5 }
    };
}