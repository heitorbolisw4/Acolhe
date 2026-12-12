using api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<IdentityUser<int>, IdentityRole<int>, int>(options)
{


    public DbSet< Psicologo> Psicologos => Set <Psicologo>();
    DbSet<Consulta> Consultas => Set<Consulta>();
    DbSet<Pagamento> Pagamentos => Set<Pagamento>();
    DbSet<Paciente> Pacientes => Set<Paciente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

}