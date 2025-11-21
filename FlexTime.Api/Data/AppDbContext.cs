using FlexTime.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FlexTime.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Tarefa> Tarefas => Set<Tarefa>();
    public DbSet<Checkin> Checkins => Set<Checkin>();
    public DbSet<Horario> Horarios => Set<Horario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Nome).IsRequired().HasMaxLength(150);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
        });

        modelBuilder.Entity<Tarefa>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Titulo).IsRequired().HasMaxLength(200);
            entity.HasOne(t => t.Usuario)
                  .WithMany(u => u.Tarefas)
                  .HasForeignKey(t => t.UsuarioId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Checkin>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.HasOne(c => c.Usuario)
                  .WithMany(u => u.Checkins)
                  .HasForeignKey(c => c.UsuarioId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Horario>(entity =>
        {
            entity.HasKey(h => h.Id);
            entity.HasOne(h => h.Usuario)
                  .WithMany(u => u.Horarios)
                  .HasForeignKey(h => h.UsuarioId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
