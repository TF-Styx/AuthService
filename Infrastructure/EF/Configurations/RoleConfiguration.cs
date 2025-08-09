using Domain.Models;
using Domain.ValueObjects.Role;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EF.Configurations
{
    internal sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Roles");
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Id)
                .HasConversion(roleId => roleId.Value, dbValue => new IdRole(dbValue))
                .HasColumnName("Id")
                .ValueGeneratedOnAdd()
                .IsRequired();

            builder.Property(r => r.Name)
                .HasConversion(roleName => roleName.Value, dbValue => new RoleName(dbValue))
                .HasColumnName("Name")
                .IsRequired();
        }
    }
}
