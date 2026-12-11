using api.Domain;
using Microsoft.EntityFrameworkCore;

namespace api.Data;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    


    DbSet< Psicologo> Psicologos => Set <Psicologo>();
    DbSet<Consulta> Consultas => Set<Consulta>();
    DbSet<Pagamento> Pagamentos => Set<Pagamento>();
    DbSet<Paciente> Pacientes => Set<Paciente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
       modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

}