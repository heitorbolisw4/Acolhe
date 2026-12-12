using api.Data;
using api.Endpoints;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

var conn = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("ConnectionStrings:Default não configurada");


builder.Services.AddDbContext<AppDbContext>( o => o.UseNpgsql( conn ) );
builder.Services.AddIdentityApiEndpoints<IdentityUser<int>>().AddEntityFrameworkStores<AppDbContext>();
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.MapIdentityApi<IdentityUser<int>>();
app.MapAuthEndpoints();
app.Run();
