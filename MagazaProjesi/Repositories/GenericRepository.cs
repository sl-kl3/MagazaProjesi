
using MagazaProjesi.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MagazaProjesi.Repositories
{
    public class GenericRepository<T> where T : class, new()
    {
        DatabaseConnection c = new DatabaseConnection();

        // Listeleme
        public List<T> TListAll()
        {
            return c.Set<T>().ToList();
        }

        // Ekleme
        public void TAdd(T p)
        {
            c.Set<T>().Add(p);
            c.SaveChanges();
        }

        // Silme
        public void TRemove(T p)
        {
            c.Set<T>().Remove(p);
            c.SaveChanges();
        }

        // Güncelleme
        public void TUpdate(T p)
        {
            c.Set<T>().Update(p);
            c.SaveChanges();
        }

        // ID ile kayıt bulma
        public T? TGet(int id)
        {
            return c.Set<T>().Find(id);
        }

        // İlişkili tablo ile listeleme
        public List<T> TListAll(string p)
        {
            return c.Set<T>().Include(p).ToList();
        }

        // Filtreli listeleme
        public List<T> TListAll(
            Expression<Func<T, bool>>? filter = null,
            string? include = null)
        {
            IQueryable<T> query = c.Set<T>();

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (!string.IsNullOrEmpty(include))
            {
                query = query.Include(include);
            }

            return query.ToList();
        }
    }
}
