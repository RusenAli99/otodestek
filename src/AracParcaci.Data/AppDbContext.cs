using AracParcaci.Entities;
using Microsoft.EntityFrameworkCore;

namespace AracParcaci.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> secenekler) : base(secenekler)
    {
    }

    public DbSet<Marka> Markalar => Set<Marka>();
    public DbSet<AracModel> AracModelleri => Set<AracModel>();
    public DbSet<Parca> Parcalar => Set<Parca>();
    public DbSet<ParcaAracUyumu> ParcaAracUyumlari => Set<ParcaAracUyumu>();
    public DbSet<Cari> Cariler => Set<Cari>();
    public DbSet<StokHareketi> Islemler => Set<StokHareketi>();
    public DbSet<IslemKalemi> IslemKalemleri => Set<IslemKalemi>();
    public DbSet<AiKayit> AiKayitlari => Set<AiKayit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Marka>(e =>
        {
            e.ToTable("Markalar");
            e.Property(x => x.Ad).HasMaxLength(80).IsRequired();
            e.HasIndex(x => x.Ad).IsUnique();
            e.HasMany(x => x.Modeller).WithOne(x => x.Marka).HasForeignKey(x => x.MarkaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AracModel>(e =>
        {
            e.ToTable("AracModelleri");
            e.Property(x => x.ModelAdi).HasMaxLength(120).IsRequired();
            e.Property(x => x.KasaTipi).HasMaxLength(40).IsRequired();
            e.Property(x => x.MotorKodu).HasMaxLength(40).IsRequired();
            e.Ignore(x => x.GorunenAd);
        });

        modelBuilder.Entity<Parca>(e =>
        {
            e.ToTable("Parcalar");
            e.HasDiscriminator<string>("ParcaTipi")
                .HasValue<OrijinalParca>("Orijinal")
                .HasValue<MuadilParca>("Muadil")
                .HasValue<SarfMalzeme>("Sarf");
            e.Property(x => x.ParcaKodu).HasMaxLength(40).IsRequired();
            e.HasIndex(x => x.ParcaKodu).IsUnique();
            e.Property(x => x.OemNo).HasMaxLength(40);
            e.Property(x => x.Barkod).HasMaxLength(32);
            e.HasIndex(x => x.Barkod).IsUnique().HasFilter("[Barkod] IS NOT NULL");
            e.Property(x => x.Ad).HasMaxLength(160).IsRequired();
            e.Property(x => x.RafKonumu).HasMaxLength(40);
            e.Property(x => x.AlisFiyati).HasPrecision(18, 2);
            e.Property(x => x.SatisFiyati).HasPrecision(18, 2);
            e.Property<string>("ParcaTipi").HasMaxLength(20);
        });

        modelBuilder.Entity<OrijinalParca>().Property(x => x.UreticiMarka).HasMaxLength(80).IsRequired(false);
        modelBuilder.Entity<MuadilParca>(e =>
        {
            e.Property(x => x.MuadilMarka).HasMaxLength(80).IsRequired(false);
            e.Property(x => x.KaliteSinifi).HasMaxLength(10).IsRequired(false);
        });
        modelBuilder.Entity<SarfMalzeme>(e =>
        {
            e.Property(x => x.Birim).HasMaxLength(20).IsRequired(false);
        });

        modelBuilder.Entity<ParcaAracUyumu>(e =>
        {
            e.ToTable("ParcaAracUyumu");
            e.Property(x => x.Not).HasMaxLength(200);
            e.HasIndex(x => new { x.ParcaId, x.AracModelId }).IsUnique();
            e.HasOne(x => x.Parca).WithMany(x => x.Uyumlar).HasForeignKey(x => x.ParcaId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.AracModel).WithMany(x => x.Uyumlar).HasForeignKey(x => x.AracModelId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Cari>(e =>
        {
            e.ToTable("Cariler");
            e.HasDiscriminator<string>("CariTipi")
                .HasValue<Musteri>("Musteri")
                .HasValue<UstaServis>("UstaServis")
                .HasValue<Tedarikci>("Tedarikci");
            e.Property(x => x.Kod).HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.Kod).IsUnique();
            e.Property(x => x.Unvan).HasMaxLength(160).IsRequired();
            e.Property(x => x.Telefon).HasMaxLength(30);
            e.Property(x => x.Eposta).HasMaxLength(120);
            e.Property(x => x.Adres).HasMaxLength(250);
            e.Property(x => x.Bakiye).HasPrecision(18, 2);
            e.Property<string>("CariTipi").HasMaxLength(20);
        });

        modelBuilder.Entity<Musteri>(e =>
        {
            e.Property(x => x.TcVergiNo).HasMaxLength(20).IsRequired(false);
            e.Property(x => x.MusteriSinifi).HasMaxLength(40).IsRequired(false);
        });
        modelBuilder.Entity<UstaServis>(e =>
        {
            e.Property(x => x.YetkiliKisi).HasMaxLength(80).IsRequired(false);
            e.Property(x => x.Uzmanlik).HasMaxLength(80).IsRequired(false);
        });
        modelBuilder.Entity<Tedarikci>().Property(x => x.VergiDairesi).HasMaxLength(80).IsRequired(false);

        modelBuilder.Entity<StokHareketi>(e =>
        {
            e.ToTable("Islemler");
            e.HasDiscriminator<string>("IslemTipi")
                .HasValue<AlisHareketi>("Alis")
                .HasValue<SatisHareketi>("Satis")
                .HasValue<IadeHareketi>("Iade");
            e.Property(x => x.IslemNo).HasMaxLength(30).IsRequired();
            e.HasIndex(x => x.IslemNo).IsUnique();
            e.Property(x => x.Aciklama).HasMaxLength(500);
            e.Property(x => x.AraToplam).HasPrecision(18, 2);
            e.Property(x => x.IskontoTutari).HasPrecision(18, 2);
            e.Property(x => x.KdvTutari).HasPrecision(18, 2);
            e.Property(x => x.GenelToplam).HasPrecision(18, 2);
            e.Property<string>("IslemTipi").HasMaxLength(20);
            e.HasOne(x => x.Cari).WithMany(x => x.Islemler).HasForeignKey(x => x.CariId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<IslemKalemi>(e =>
        {
            e.ToTable("IslemKalemleri");
            e.Property(x => x.BirimFiyat).HasPrecision(18, 2);
            e.Property(x => x.IskontoOrani).HasPrecision(5, 2);
            e.Property(x => x.KdvOrani).HasPrecision(5, 2);
            e.Property(x => x.SatirTutari).HasPrecision(18, 2);
            e.HasOne(x => x.Islem).WithMany(x => x.Kalemler).HasForeignKey(x => x.IslemId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Parca).WithMany().HasForeignKey(x => x.ParcaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AiKayit>(e =>
        {
            e.ToTable("AiKayitlari");
            e.Property(x => x.SorguTipi).HasMaxLength(40).IsRequired();
            e.Property(x => x.Soru).HasMaxLength(4000).IsRequired();
            e.Property(x => x.Yanit).HasMaxLength(8000).IsRequired();
            e.Property(x => x.Mod).HasMaxLength(20).IsRequired();
        });
    }
}
