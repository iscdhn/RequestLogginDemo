using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace RequestLogginDemo.Models;

public partial class AjaxDemoContext : DbContext
{
    public AjaxDemoContext()
    {
    }

    public AjaxDemoContext(DbContextOptions<AjaxDemoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<District> Districts { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<District>(entity =>
        {
            entity.HasKey(e => e.DistId).HasName("pk_distid");

            entity.Property(e => e.DistId).HasColumnName("distId");
            entity.Property(e => e.DistName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("distName");
            entity.Property(e => e.StateId).HasColumnName("stateId");

            entity.HasOne(d => d.State).WithMany(p => p.Districts)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("fk_stateid");
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.HasKey(e => e.StateId).HasName("pk_stateId");

            entity.ToTable("State");

            entity.Property(e => e.StateId).HasColumnName("stateId");
            entity.Property(e => e.StateName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("stateName");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StuId).HasName("pk_stuId");

            entity.ToTable("Student");

            entity.Property(e => e.StuId).HasColumnName("stuId");
            entity.Property(e => e.DistId).HasColumnName("distId");
            entity.Property(e => e.StateId).HasColumnName("stateId");
            entity.Property(e => e.StuDob).HasColumnName("stuDOb");
            entity.Property(e => e.StuGender)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("stuGender");
            entity.Property(e => e.StuName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("stuName");

            entity.HasOne(d => d.Dist).WithMany(p => p.Students)
                .HasForeignKey(d => d.DistId)
                .HasConstraintName("fk_distId");

            entity.HasOne(d => d.State).WithMany(p => p.Students)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("fk_stateid2");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
