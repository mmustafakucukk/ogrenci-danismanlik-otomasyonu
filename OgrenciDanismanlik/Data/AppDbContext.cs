using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OgrenciDanismanlik.Models;

namespace OgrenciDanismanlik.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<Kullanici>(options)
{
    public DbSet<Danisman> Danismanlar => Set<Danisman>();
    public DbSet<Ogrenci> Ogrenciler => Set<Ogrenci>();
    public DbSet<Ders> Dersler => Set<Ders>();
    public DbSet<Fakulte> Fakulteler => Set<Fakulte>();
    public DbSet<OgrenciDers> OgrenciDersler => Set<OgrenciDers>();
    public DbSet<Gorusme> Gorusmeler => Set<Gorusme>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Hesap silinince ona bağlı danışman / öğrenci profili de silinir.
        builder.Entity<Danisman>()
            .HasOne(d => d.Kullanici).WithOne()
            .HasForeignKey<Danisman>(d => d.KullaniciId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Ogrenci>()
            .HasOne(o => o.Kullanici).WithOne()
            .HasForeignKey<Ogrenci>(o => o.KullaniciId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Ogrenci>().HasIndex(o => o.OgrenciNo).IsUnique();

        // SQL Server çoklu cascade yolunu kabul etmediği için danışmana bağlı
        // kayıtlar uygulama tarafında boşaltılır (ClientSetNull).
        builder.Entity<Ogrenci>()
            .HasOne(o => o.Danisman).WithMany(d => d.Ogrenciler)
            .HasForeignKey(o => o.DanismanId)
            .OnDelete(DeleteBehavior.ClientSetNull);

        builder.Entity<Gorusme>()
            .HasOne(g => g.Danisman).WithMany()
            .HasForeignKey(g => g.DanismanId)
            .OnDelete(DeleteBehavior.ClientSetNull);

        // Bu alan eklenmeden önce girilen görüşmeler yapılmış görüşmelerdi.
        builder.Entity<Gorusme>()
            .Property(g => g.Durum)
            .HasDefaultValue(GorusmeDurumu.Tamamlandi)
            .HasSentinel((GorusmeDurumu)(-1));

        builder.Entity<Gorusme>()
            .HasOne(g => g.Ogrenci).WithMany(o => o.Gorusmeler)
            .HasForeignKey(g => g.OgrenciId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Ders>().HasIndex(d => d.DersKodu).IsUnique();

        // Öğrencisi olan fakülte silinemez.
        builder.Entity<Ogrenci>()
            .HasOne(o => o.Fakulte).WithMany(f => f.Ogrenciler)
            .HasForeignKey(o => o.FakulteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Fakulte>().HasIndex(f => f.Ad).IsUnique();
        builder.Entity<Fakulte>().HasData(
            Fakulte.SelcukFakulteleri.Select((ad, i) => new Fakulte { Id = i + 1, Ad = ad }));

        builder.Entity<OgrenciDers>()
            .HasOne(x => x.Ogrenci).WithMany(o => o.Dersler)
            .HasForeignKey(x => x.OgrenciId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<OgrenciDers>()
            .HasOne(x => x.Ders).WithMany()
            .HasForeignKey(x => x.DersId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<OgrenciDers>()
            .HasIndex(x => new { x.OgrenciId, x.DersId, x.Donem }).IsUnique();
    }
}
