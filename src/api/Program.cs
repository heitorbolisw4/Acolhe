using api.Data;
using api.Endpoints;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

var conn = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("ConnectionStrings:Default não configurada");


builder.Services.AddDbContext<AppDbContext>( o => o.UseNpgsql( conn ) );
builder.Services.AddIdentityApiEndpoints<IdentityUser<int>>().AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Acolhe API", Version = "v1", Description = "Backend para agenda de Psicologia" });
});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



app.UseSwagger();

app.MapGet("/", () => "Hello World!");



app.MapIdentityApi<IdentityUser<int>>();
app.MapAuthEndpoints();
app.MapConsultaEndpoints();
app.Run();
