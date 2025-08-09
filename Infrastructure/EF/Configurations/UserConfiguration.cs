using Domain.Models;
using Domain.ValueObjects.Role;
using Domain.ValueObjects.Status;
using Domain.ValueObjects.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EF.Configurations
{
    internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
    {
        private const string Case_Insensitive = "SQL_Latin1_General_CP1_CI_AS";
        private const string Case_Sensitive = "SQL_Latin1_General_CP1_CS_AS";

        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id)
                .HasColumnName("Id")
                .ValueGeneratedNever();

            #region Свойства

            // --- Login --- \\
            builder.Property(user => user.Login)
                .HasColumnName("Login")
                .HasConversion(login => login.Value, dbValue => new Login(dbValue))
                .HasMaxLength(Login.MAX_LENGTH)
                .UseCollation(Case_Insensitive)
                .IsUnicode(false)
                .IsRequired();

            builder.HasIndex(u => u.Login, "IX_Users_Login").IsUnique();

            // --- UserName --- \\
            builder.Property(user => user.UserName)
                .HasColumnName("UserName")
                .HasConversion(userNmae => userNmae.Value, dbValue => new UserName(dbValue))
                .HasMaxLength(UserName.MAX_LENGTH)
                .UseCollation(Case_Insensitive)
                .IsUnicode(false)
                .IsRequired();

            // --- Password --- \\
            builder.Property(user => user.HashPassword)
                .HasColumnName("HashPassword")
                .HasConversion(password => password.Value, dbValue => new HashPassword(dbValue))
                .UseCollation(Case_Insensitive)
                .IsUnicode(false)
                .IsRequired();

            // --- Mail --- \\
            builder.Property(user => user.Mail)
                .HasColumnName("Mail")
                .HasConversion(mail => mail.Value, dbValue => new Mail(dbValue))
                .UseCollation(Case_Insensitive)
                .IsUnicode(false)
                .IsRequired();

            builder.HasIndex(u => u.Mail, "IX_Users_Mail").IsUnique();

            // --- Dates --- \\
            builder.Property(user => user.DateRegistration).HasColumnName("DateRegistration").IsRequired();
            builder.Property(user => user.DateUpdate).HasColumnName("DateUpdate").IsRequired();
            builder.Property(user => user.DateEntry).HasColumnName("DateEntry").IsRequired(false);

            // --- Ids --- \\
            builder.Property(user => user.IdRole).HasColumnName("IdRole").HasConversion(idRole => idRole.Value, dbValue => new IdRole(dbValue)).IsRequired();
            builder.Property(user => user.IdStatus).HasColumnName("IdStatus").HasConversion(idStatus => idStatus.Value, dbValue => new IdStatus(dbValue)).IsRequired();

            #endregion

            #region Связи

            // --- Связи --- \\
            builder.HasOne(user => user.Role).WithMany().HasForeignKey(user => user.IdRole).IsRequired().OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(user => user.Status).WithMany().HasForeignKey(user => user.IdStatus).IsRequired().OnDelete(DeleteBehavior.Restrict);

            #endregion

            builder.Ignore("_events");
        }
    }
}
