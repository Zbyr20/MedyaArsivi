using Arsiv.Entities;
using Microsoft.EntityFrameworkCore;

namespace Arsiv.Data
{
    public class ArsivDbContext : DbContext
    {
        // Her DbSet veritabanında bir tabloya karşılık gelir
        public DbSet<MedyaOgesi> Medyalar => Set<MedyaOgesi>();
        public DbSet<Koleksiyon> Koleksiyonlar => Set<Koleksiyon>();
        public DbSet<Etiket> Etiketler => Set<Etiket>();
        public DbSet<MedyaEtiket> MedyaEtiketler => Set<MedyaEtiket>();
        public DbSet<YapayZekaKaydi> YapayZekaKayitlari => Set<YapayZekaKaydi>();

        // Uygulama ve migration komutları bunu kullanır
        public ArsivDbContext() { }

        // Testler kendi (bellek içi) veritabanını bununla verir
        public ArsivDbContext(DbContextOptions<ArsivDbContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlite("Data Source=arsiv.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // --- Kalıtım: 4 tür TEK tabloda (TPH) ---
            modelBuilder.Entity<MedyaOgesi>(e =>
            {
                e.ToTable("Medyalar");
                e.Ignore(m => m.Tur);   // Tur hesaplanan bir özellik, sütun değil

                e.HasDiscriminator<string>("MedyaTipi")
                    .HasValue(typeof(Fotograf), nameof(MedyaTuru.Fotograf))
                    .HasValue(typeof(Video), nameof(MedyaTuru.Video))
                    .HasValue(typeof(Belge), nameof(MedyaTuru.Belge))
                    .HasValue(typeof(Ses), nameof(MedyaTuru.Ses));

                e.Property(m => m.Baslik).IsRequired().HasMaxLength(200);
                e.Property(m => m.DosyaYolu).IsRequired();

                // 1-N: koleksiyon silinirse medya silinmez, koleksiyonsuz kalır
                e.HasOne(m => m.Koleksiyon)
                 .WithMany(k => k.Medyalar)
                 .HasForeignKey(m => m.KoleksiyonId)
                 .OnDelete(DeleteBehavior.SetNull);
            });

            // --- N-N: ara tablo, bileşik anahtar ---
            modelBuilder.Entity<MedyaEtiket>(e =>
            {
                e.ToTable("MedyaEtiketler");
                e.HasKey(me => new { me.MedyaId, me.EtiketId });

                e.HasOne(me => me.Medya)
                 .WithMany(m => m.Etiketler)
                 .HasForeignKey(me => me.MedyaId);

                e.HasOne(me => me.Etiket)
                 .WithMany(et => et.Medyalar)
                 .HasForeignKey(me => me.EtiketId);
            });

            modelBuilder.Entity<Etiket>(e =>
            {
                e.Property(et => et.Ad).IsRequired().HasMaxLength(50);
                e.HasIndex(et => et.Ad).IsUnique();   // aynı etiket iki kez olmasın
            });

            modelBuilder.Entity<Koleksiyon>(e =>
                e.Property(k => k.Ad).IsRequired().HasMaxLength(100));

            modelBuilder.Entity<YapayZekaKaydi>(e =>
                e.HasOne(y => y.Medya)
                 .WithMany()
                 .HasForeignKey(y => y.MedyaId));
        }
    }
}