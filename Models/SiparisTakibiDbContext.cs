using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SiparisTakibi.Models;

public partial class SiparisTakibiDbContext : DbContext
{
    public SiparisTakibiDbContext()
    {
    }

    public SiparisTakibiDbContext(DbContextOptions<SiparisTakibiDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Musteri> Musteris { get; set; }

    public virtual DbSet<Sipari> Siparis { get; set; }

    public virtual DbSet<SiparisDetay> SiparisDetays { get; set; }

    public virtual DbSet<Urun> Uruns { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=SiparisTakibiDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Musteri>(entity =>
        {
            entity.HasKey(e => e.MusteriId).HasName("PK__Musteri__72624471854F4126");

            entity.ToTable("Musteri");

            entity.HasIndex(e => e.MusteriAdi, "IX_Musteri_MusteriAdi");

            entity.HasIndex(e => e.MusteriKodu, "UQ__Musteri__4FFEC1D1BBF0CE70").IsUnique();

            entity.Property(e => e.MusteriId).HasColumnName("MusteriID");
            entity.Property(e => e.MusteriAdi).HasMaxLength(100);
            entity.Property(e => e.MusteriKodu).HasMaxLength(50);
            entity.Property(e => e.Telefon).HasMaxLength(20);
            entity.Property(e => e.ToplamBakiye).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<Sipari>(entity =>
        {
            entity.HasKey(e => e.SiparisId).HasName("PK__Siparis__C3F03BDD47701C59");

            entity.ToTable(tb => tb.HasTrigger("TRG_BakiyeGuncelle"));

            entity.HasIndex(e => e.IslemNo, "UQ__Siparis__246DDB3858E1FA64").IsUnique();

            entity.Property(e => e.SiparisId).HasColumnName("SiparisID");
            entity.Property(e => e.Durumu)
                .HasMaxLength(50)
                .HasDefaultValue("Beklemede");
            entity.Property(e => e.IslemNo).HasMaxLength(50);
            entity.Property(e => e.IslemTarih)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.MusteriId).HasColumnName("MusteriID");
            entity.Property(e => e.ParaBirimi)
                .HasMaxLength(10)
                .HasDefaultValue("TL");
            entity.Property(e => e.Tutar).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Musteri).WithMany(p => p.Siparis)
                .HasForeignKey(d => d.MusteriId)
                .HasConstraintName("FK_Siparis_Musteri");
        });

        modelBuilder.Entity<SiparisDetay>(entity =>
        {
            entity.HasKey(e => e.SiparisDetayId).HasName("PK__SiparisD__DA4BD832DE310116");

            entity.ToTable("SiparisDetay", tb => tb.HasTrigger("TRG_StokDus"));

            entity.Property(e => e.SiparisDetayId).HasColumnName("SiparisDetayID");
            entity.Property(e => e.Fiyat).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Miktar).HasDefaultValue(1);
            entity.Property(e => e.ParaBirimi)
                .HasMaxLength(10)
                .HasDefaultValue("TL");
            entity.Property(e => e.SiparisId).HasColumnName("SiparisID");
            entity.Property(e => e.UrunId).HasColumnName("UrunID");

            entity.HasOne(d => d.Siparis).WithMany(p => p.SiparisDetays)
                .HasForeignKey(d => d.SiparisId)
                .HasConstraintName("FK_SiparisDetay_Siparis");

            entity.HasOne(d => d.Urun).WithMany(p => p.SiparisDetays)
                .HasForeignKey(d => d.UrunId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SiparisDetay_Urun");
        });

        modelBuilder.Entity<Urun>(entity =>
        {
            entity.HasKey(e => e.UrunId).HasName("PK__Urun__623D364BAC5C7D0B");

            entity.ToTable("Urun");

            entity.HasIndex(e => e.UrunAdi, "IX_Urun_UrunAdi");

            entity.HasIndex(e => e.UrunKodu, "UQ__Urun__778BF1A603B464EB").IsUnique();

            entity.Property(e => e.UrunId).HasColumnName("UrunID");
            entity.Property(e => e.Fiyat).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Marka).HasMaxLength(100);
            entity.Property(e => e.UrunAdi).HasMaxLength(150);
            entity.Property(e => e.UrunKodu).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
