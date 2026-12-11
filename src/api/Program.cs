using api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var conn = builder.Configuration.GetConnectionString("Default");


builder.Services.AddDbContext<AppDbContext>( o => o.UseNpgsql( conn ));
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
