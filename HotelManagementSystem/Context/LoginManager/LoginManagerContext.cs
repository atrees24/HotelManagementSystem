using System;
using System.Collections.Generic;
using HotelManagementSystem.Entities.LoginManager;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Context.LoginManager;

public partial class LoginManagerContext : DbContext
{
    public LoginManagerContext()
    {
    }

    public LoginManagerContext(DbContextOptions<LoginManagerContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Frontend> Frontends { get; set; }

    public virtual DbSet<Kitchen> Kitchens { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer(
                System.Configuration.ConfigurationManager
                .ConnectionStrings["LoginManagerConnection"]
                .ConnectionString);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("SQL_Latin1_General_CP1_CI_AS");

        modelBuilder.Entity<Frontend>(entity =>
        {
            entity.ToTable("Frontend"); 

            entity.HasKey(e => e.UserName).HasName("PK_Table");

            entity.Property(e => e.UserName).HasColumnName("user_name"); 
            entity.Property(e => e.Password).HasColumnName("pass_word"); 
        });

        modelBuilder.Entity<Kitchen>(entity =>
        {
            entity.ToTable("Kitchen");

            entity.HasKey(e => e.UserName).HasName("PK__kitchen__7628B51D2FDAF8B5");

            entity.Property(e => e.UserName).HasColumnName("user_name");
            entity.Property(e => e.Password).HasColumnName("pass_word"); 
        });
    }
}