using DDB.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DDB.Persistence.Configurations;

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.HasKey(eventEntity => eventEntity.Id);

        builder.Property(eventEntity => eventEntity.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(eventEntity => eventEntity.Location)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(eventEntity => eventEntity.EventDate)
            .IsRequired();

        builder.HasMany(eventEntity => eventEntity.Reservations)
            .WithOne(reservation => reservation.Event)
            .HasForeignKey(reservation => reservation.EventId)
            .IsRequired();

        builder.HasOne(eventEntity => eventEntity.TicketInventory)
            .WithOne(inventory => inventory.Event)
            .HasForeignKey<TicketInventory>(inventory => inventory.EventId)
            .IsRequired();
    }
}
