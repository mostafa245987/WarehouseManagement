using WarehouseGUI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(opt =>
{
    opt.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});

// Register our data-structure services as singletons so state persists for the lifetime of the app
builder.Services.AddSingleton<OrderService>();
builder.Services.AddSingleton<WarehouseService>();

var app = builder.Build();

// Serve the HTML/CSS/JS frontend from wwwroot/
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
