using ShopApi.Data;
using ShopApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<ShopRepository>();
builder.Services.AddSingleton<ProductCache>();

var app = builder.Build();
app.MapControllers();
app.Run();
