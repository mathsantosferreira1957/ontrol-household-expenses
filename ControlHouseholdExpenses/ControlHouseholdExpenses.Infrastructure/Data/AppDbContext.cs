using Microsoft.EntityFrameworkCore;
using ControlHouseholdExpenses.Domain.Entities;
using ControlHouseholdExpenses.Domain.Common;
using ControlHouseholdExpenses.Domain.ValueObjects;

namespace ControlHouseholdExpenses.Infrastructure.Data
{
    /// <summary>
    /// Contexto do banco de dados da aplicação.
    /// Responsável por mapear as entidades para as tabelas do banco.
    /// </summary>
    /// <remarks>
    /// Utiliza Entity Framework Core para gerenciamento das entidades
    /// e execução das migrations.
    /// </remarks>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<People> People { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<User> User { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(u => u.Nome)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(u => u.Username)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(u => u.Email)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.HasIndex(u => u.Username)
                    .IsUnique();

                entity.HasIndex(u => u.Email)
                    .IsUnique();

                entity.Property(u => u.Senha)
                    .HasConversion(
                        senha => senha.Valor,
                        valor => new SenhaHash(valor))
                    .IsRequired()
                    .HasMaxLength(500);
            });
        }

        public override int SaveChanges()
        {
            var entries = ChangeTracker
                .Entries<BaseEntity>();

            foreach (var entityEntry in entries)
            {
                if (entityEntry.State == EntityState.Added)
                {
                    entityEntry.Entity.CreatedAt = DateTime.UtcNow;
                }

                if (entityEntry.State == EntityState.Modified)
                {
                    entityEntry.Entity.UpdatedAt = DateTime.UtcNow;
                }
            }

            return base.SaveChanges();
        }
    }
}


