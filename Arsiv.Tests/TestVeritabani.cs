using Arsiv.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Arsiv.Tests
{
    // Her test için bellekte sıfırdan bir veritabanı kurar; gerçek arsiv.db'ye dokunulmaz.
    // xUnit her testte yeni nesne oluşturur, bitince Dispose çağırır.
    public abstract class TestVeritabani : IDisposable
    {
        private readonly SqliteConnection _baglanti;
        private readonly string _klasor;
        protected ArsivDbContext Context { get; }

        protected TestVeritabani()
        {
            _baglanti = new SqliteConnection("Data Source=:memory:");
            _baglanti.Open();   // bağlantı kapanırsa bellekteki veritabanı silinir

            Context = new ArsivDbContext(
                new DbContextOptionsBuilder<ArsivDbContext>().UseSqlite(_baglanti).Options);
            Context.Database.Migrate();

            _klasor = Directory.CreateTempSubdirectory("arsiv-test-").FullName;
        }

        protected string DosyaOlustur(string ad, int boyut = 10)
        {
            string yol = Path.Combine(_klasor, ad);
            File.WriteAllBytes(yol, new byte[boyut]);
            return yol;
        }

        public void Dispose()
        {
            Context.Dispose();
            _baglanti.Dispose();
            Directory.Delete(_klasor, recursive: true);
        }
    }
}