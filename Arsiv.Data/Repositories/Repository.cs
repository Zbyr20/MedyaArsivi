using Microsoft.EntityFrameworkCore;

namespace Arsiv.Data.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        // protected: alt sınıflar (MedyaRepository) da kullanabilsin
        protected readonly ArsivDbContext _context;
        protected readonly DbSet<T> _set;

        public Repository(ArsivDbContext context)
        {
            _context = context;
            _set = context.Set<T>();
        }

        public virtual T? Getir(int id) => _set.Find(id);

        public virtual List<T> Listele() => _set.ToList();

        public void Ekle(T varlik)
        {
            _set.Add(varlik);
            _context.SaveChanges();
        }

        public void Guncelle(T varlik)
        {
            _set.Update(varlik);
            _context.SaveChanges();
        }

        public void Sil(T varlik)
        {
            _set.Remove(varlik);
            _context.SaveChanges();
        }
    }
}