using System;
using System.Collections.Generic;
using DAL.EF.Tables;
using Microsoft.EntityFrameworkCore;

namespace DAL.EF;

public partial class HospitalMgmtSysDbContext : DbContext
{
    public HospitalMgmtSysDbContext()
    {
    }

    public HospitalMgmtSysDbContext(DbContextOptions<HospitalMgmtSysDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AdminUser> AdminUsers { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Doctor> Doctors { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=DbConn");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AdminUser>(entity =>
        {
            entity.HasIndex(e => e.Username, "UQ_AdminUsers_Username").IsUnique();

            entity.Property(e => e.Username).HasMaxLength(250);
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.Property(e => e.DutyStatus)
                .HasMaxLength(50)
                .HasDefaultValue("Available");

            entity.HasOne(d => d.Dept).WithMany(p => p.Doctors)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
