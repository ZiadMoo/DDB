using DDB.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DDB.Persistence.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.HasKey(reservation => reservation.Id);

        builder.Property(reservation => reservation.Status)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(reservation => reservation.Quantity)
            .IsRequired();

        builder.Property(reservation => reservation.IdempotencyKey)
            .IsRequired();

        builder.Property(reservation => reservation.CreatedAt)
            .IsRequired();

        builder.HasIndex(reservation => reservation.IdempotencyKey)
            .IsUnique();
    }
}
