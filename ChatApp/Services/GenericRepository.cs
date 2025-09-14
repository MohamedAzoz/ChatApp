using ChatApp.Context;
using ChatApp.Interfaces;

namespace ChatApp.Services
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly AppDbContext context;

        public GenericRepository(AppDbContext _context)
        {
            context = _context;
        }
        public T Add(T entity)
        {
           context.Set<T>().Add(entity);
            return entity;
        }

        public void Delete(T entity)
        {
            context.Set<T>().Remove(entity);
        }

        public IEnumerable<T> GetAll()
        {
           return context.Set<T>().ToList();
        }

        public T GetById(int id)
        {
            var item= context.Set<T>().Find(id);
            if (item != null)
                return item;
            else
            throw new ArgumentNullException("Not Found");
        }

        public void Update(T entity)
        {
            context.Set<T>().Update(entity);
        }
    }
}
