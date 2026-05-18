using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using PlacesApp.DAL.Interfaces;
using PlacesApp.DAL.Context;

namespace PlacesApp.DAL.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly PlacesDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(PlacesDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public IEnumerable<T> GetAll() => _dbSet.ToList();
        public T Get(int id) => _dbSet.Find(id);
        public void Create(T item) => _dbSet.Add(item);
        public void Update(T item) => _context.Entry(item).State = EntityState.Modified;
        public void Delete(int id)
        {
            var item = _dbSet.Find(id);
            if (item != null) _dbSet.Remove(item);
        }
    }
}