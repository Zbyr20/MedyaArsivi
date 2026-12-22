namespace Arsiv.Data.Repositories
{
    // T yerine hangi sınıf gelirse onun için CRUD sözleşmesi
    public interface IRepository<T> where T : class
    {
        T? Getir(int id);
        List<T> Listele();
        void Ekle(T varlik);
        void Guncelle(T varlik);
        void Sil(T varlik);
    }
}