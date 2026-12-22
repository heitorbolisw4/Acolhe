using api.Data;
using api.Endpoints;
using api.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

var conn = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("ConnectionStrings:Default não configurada");

var origens = "PoliticasFrontend";
builder.Services.AddCors( o =>
{
   o.AddPolicy(name: origens, 
   policy =>
   {
       policy.WithOrigins("http://localhost:5193").AllowAnyHeader().AllowAnyMethod();
   });
});

builder.Services.AddDbContext<AppDbContext>( o => o.UseNpgsql( conn ) );
builder.Services.AddIdentityApiEndpoints<IdentityUser<int>>().AddEntityFrameworkStores<AppDbContext>();


builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddExceptionHandler<ConflitoDeHorarioHandler>();

builder.Services.AddAuthorization();

var app = builder.Build();

// DomainException → 400 (DomainExceptionHandler); demais exceções → 500 ProblemDetails + log
app.UseExceptionHandler();
app.UseCors(origens);

app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();
app.MapConsultaEndpoints();
app.MapPacienteEndpoints();
app.MapPsicologoEndpoints();
app.MapPagamentoEndpoints();
app.Run();
