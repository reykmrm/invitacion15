using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace Restaurante.Models.Tables;

public partial class RestauranteContext : DbContext
{
    public RestauranteContext()
    {
    }

    public RestauranteContext(DbContextOptions<RestauranteContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Invitado> Invitados { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=REYK\\SQLEXPRESS;Initial Catalog=Restaurante;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Invitado>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__invitado__3213E83F64F3CFD1");

            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(dateadd(hour,(-5),getutcdate()))");

            entity.HasOne(d => d.AcompanantedeNavigation).WithMany(p => p.InverseAcompanantedeNavigation).HasConstraintName("FK_invitados_acompanante");
        });


        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
