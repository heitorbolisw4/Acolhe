
using api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace api.Data.Config;



public class PagamentoConfiguration : IEntityTypeConfiguration<Pagamento>
{
    public void Configure(EntityTypeBuilder<Pagamento> builder)
    {
        builder.HasOne( c => c.Consulta).WithOne(p => p.Pagamento).HasForeignKey<Pagamento>(p => p.ConsultaId);

        builder.Property( p => p.Valor ).HasPrecision(18,2);
        builder.Property( p => p.Status ).HasConversion<string>();
        builder.Property( p => p.Forma ).HasConversion<string>();


    }

}