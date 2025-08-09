using Domain.Models;
using Domain.ValueObjects.Status;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EF.Configurations
{
    internal sealed class StatusConfiguration : IEntityTypeConfiguration<Status>
    {
        public void Configure(EntityTypeBuilder<Status> builder)
        {
            builder.ToTable("Statuses");
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Id)
                .HasConversion(statusId => statusId.Value, dbValue => new IdStatus(dbValue))
                .HasColumnName("Id")
                .ValueGeneratedOnAdd()
                .IsRequired();

            builder.Property(s => s.Name)
                .HasConversion(statusName => statusName.Value, dbValue => new StatusName(dbValue))
                .HasColumnName("Name")
                .IsRequired();
        }
    }
}
