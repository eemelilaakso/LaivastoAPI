using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LaivastoAPI.Models;

public partial class LaivaDbContext : DbContext
{
    public LaivaDbContext()
    {
    }

    public LaivaDbContext(DbContextOptions<LaivaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Laiva> Laivas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        //=> optionsBuilder.UseSqlServer("Data Source=87.92.217.180;Initial Catalog=LaivaDB;User ID=eemeli;Password=5vtQss#95;Encrypt=True;TrustServerCertificate=True;");
        => optionsBuilder.UseSqlServer("Server=tcp:deveemeli.database.windows.net,1433;Initial Catalog = LaivaDB; Persist Security Info=False;User ID = eemel; Password=5vtQss#95;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;");
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Laiva>(entity =>
        {
            entity.ToTable("Laiva");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Col).HasColumnName("col");
            entity.Property(e => e.Koko).HasColumnName("koko");
            entity.Property(e => e.Mode).HasColumnName("mode");
            entity.Property(e => e.Row).HasColumnName("row");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
