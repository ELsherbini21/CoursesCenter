using Courses.BussinessLogicLayer.Interfaces;
using Courses.DataAccessLayer;
using Courses.DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Courses.BussinessLogicLayer.Repos
{
    public class GenericRepo<T> : IGenericRepo<T> where T : BaseEntity
    {
        private protected readonly AppDbContext _appDbContext;

        private readonly DbSet<T> _dbSet;

        public GenericRepo(AppDbContext appDbContext)
        {
            this._appDbContext = appDbContext;
            this._dbSet = appDbContext.Set<T>();
        }

        public IEnumerable<T> GetAll() => _appDbContext.Set<T>().ToList();


        public T GetById(int id) => _appDbContext.Set<T>().Find(id);

        public void Add(T entity) => _appDbContext.Add(entity);

        public void Update(T entity) => _appDbContext.Update(entity);

        public void Delete(T entity) => _appDbContext.Remove(entity);

        public IQueryable<T> GetAllIncluding(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            return query;
        }




    }


}



