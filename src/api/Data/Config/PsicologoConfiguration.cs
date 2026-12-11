using api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace api.Data.Config;



public class PsicologoConfiguration : IEntityTypeConfiguration<Psicologo>
{
    public void Configure(EntityTypeBuilder<Psicologo> builder)
    
    {
        builder.Property(p => p.Nome).HasMaxLength(50);
        builder.HasOne( p => p.User).WithOne().HasForeignKey<Psicologo>(p => p.UserId);
        
        builder.HasMany(p => p.Consultas).WithOne(c => c.Psicologo).HasForeignKey(c => c.PsicologoId);
        builder.HasIndex(p => p.Crp).IsUnique();
    }

}