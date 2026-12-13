using DDB.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DDB.Persistence.Configurations;

public class TicketInventoryConfiguration : IEntityTypeConfiguration<TicketInventory>
{
    public void Configure(EntityTypeBuilder<TicketInventory> builder)
    {
        builder.HasKey(inventory => inventory.EventId);

        builder.Property(inventory => inventory.TotalQuantity)
            .IsRequired();

        builder.Property(inventory => inventory.ReservedQuantity)
            .IsRequired();

        builder.Property(inventory => inventory.SoldQuantity)
            .IsRequired();
    }
}
