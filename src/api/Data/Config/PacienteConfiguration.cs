using api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace api.Data.Config;


public class PacienteConfiguration : IEntityTypeConfiguration<Paciente>
{
    public void Configure(EntityTypeBuilder<Paciente> builder)
    {
        builder.Property(p => p.Nome).HasMaxLength(50);

        builder.HasOne(p => p.Psicologo).WithMany().HasForeignKey(p => p.PsicologoId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(p => new { p.PsicologoId, p.Nome });
    }
}