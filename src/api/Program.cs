using api.Data;
using api.Endpoints;
using api.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;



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
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Acolhe API", Version = "v1", Description = "Backend para agenda de Psicologia" });

    options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Description = "Cole o token aqui."
        

    });

    options.AddSecurityRequirement( document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("bearer", document)] = []
    });
});


var app = builder.Build();

// DomainException → 400 (DomainExceptionHandler); demais exceções → 500 ProblemDetails + log
app.UseExceptionHandler();
app.UseCors(origens);
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



app.UseSwagger();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => "Hello World!");



//app.MapIdentityApi<IdentityUser<int>>();
app.MapAuthEndpoints();
app.MapConsultaEndpoints();
app.MapPacienteEndpoints();
app.MapPsicologoEndpoints();
app.MapPagamentoEndpoints();
app.Run();
