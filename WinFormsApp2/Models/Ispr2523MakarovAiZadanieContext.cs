using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace WinFormsApp2.Models;

public partial class Ispr2523MakarovAiZadanieContext : DbContext
{
    public Ispr2523MakarovAiZadanieContext()
    {
    }

    public Ispr2523MakarovAiZadanieContext(DbContextOptions<Ispr2523MakarovAiZadanieContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cateorium> Cateoria { get; set; }

    public virtual DbSet<PunktiVidachi> PunktiVidachis { get; set; }

    public virtual DbSet<Tovar> Tovars { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Zakaz> Zakazs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=cfif31.ru;username=ISPr25-23_MakarovAI;password=ISPr25-23_MakarovAI;port=3306;database=ISPr25-23_MakarovAI_Zadanie", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.45-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Cateorium>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("cateoria");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(45)
                .HasColumnName("name");
        });

        modelBuilder.Entity<PunktiVidachi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("punkti_vidachi");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(128)
                .HasColumnName("address");
        });

        modelBuilder.Entity<Tovar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("tovar");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Articul)
                .HasMaxLength(6)
                .HasColumnName("articul");
            entity.Property(e => e.Categoria).HasColumnName("categoria");
            entity.Property(e => e.Colichestvo).HasColumnName("colichestvo");
            entity.Property(e => e.EdenitsaIszmereniya)
                .HasMaxLength(5)
                .HasColumnName("edenitsa_iszmereniya");
            entity.Property(e => e.Naiminovanie)
                .HasMaxLength(45)
                .HasColumnName("naiminovanie");
            entity.Property(e => e.Opistanie)
                .HasMaxLength(256)
                .HasColumnName("opistanie");
            entity.Property(e => e.Photo)
                .HasColumnType("mediumblob")
                .HasColumnName("photo");
            entity.Property(e => e.Postovshik)
                .HasMaxLength(45)
                .HasColumnName("postovshik");
            entity.Property(e => e.Proizvoditel)
                .HasMaxLength(45)
                .HasColumnName("proizvoditel");
            entity.Property(e => e.Skidka).HasColumnName("skidka");
            entity.Property(e => e.Tsena).HasColumnName("tsena");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("user");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Fio)
                .HasMaxLength(64)
                .HasColumnName("FIO");
            entity.Property(e => e.Login)
                .HasMaxLength(45)
                .HasColumnName("login");
            entity.Property(e => e.Parol)
                .HasMaxLength(45)
                .HasColumnName("parol");
            entity.Property(e => e.RolSotrudnika)
                .HasMaxLength(45)
                .HasColumnName("rol_sotrudnika");
        });

        modelBuilder.Entity<Zakaz>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("zakaz");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AddressPunktaVidachi).HasColumnName("address_punkta_vidachi");
            entity.Property(e => e.Articul)
                .HasMaxLength(45)
                .HasColumnName("articul");
            entity.Property(e => e.DataDostavki)
                .HasMaxLength(45)
                .HasColumnName("data_dostavki");
            entity.Property(e => e.DataZakaza)
                .HasMaxLength(45)
                .HasColumnName("data_zakaza");
            entity.Property(e => e.FioAvtorizirovannogoClienta)
                .HasMaxLength(45)
                .HasColumnName("FIO_avtorizirovannogo_clienta");
            entity.Property(e => e.KodPoluchenia).HasColumnName("kod_poluchenia");
            entity.Property(e => e.Status)
                .HasMaxLength(45)
                .HasColumnName("status");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
