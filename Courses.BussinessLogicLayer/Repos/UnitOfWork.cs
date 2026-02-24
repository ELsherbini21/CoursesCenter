using Courses.BussinessLogicLayer.Interfaces;
using Courses.DataAccessLayer;
using Courses.DataAccessLayer.Models;
using Courses.DataAccessLayer.Models.ChatModels;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Linq.Expressions;

namespace Courses.BussinessLogicLayer.Repos
{
    public class UnitOfWork : IUnitOfWork
    {
        private Hashtable _publicRepoToReturn;
        private DbContextOptions<AppDbContext> _options;
        private AppDbContext _appDbContext;

        public UnitOfWork()
        {
            _options = new DbContextOptions<AppDbContext>();
            _publicRepoToReturn = new Hashtable();
            _appDbContext = new AppDbContext(_options);
        }

        public IGenericRepo<T> Repo<T>() where T : BaseEntity
        {
            var keyOfRepo = typeof(T).Name;

            if (!_publicRepoToReturn.ContainsKey(keyOfRepo))
            {
                var genericRepo = new GenericRepo<T>(_appDbContext);

                _publicRepoToReturn.Add(keyOfRepo, genericRepo);
            }

            return _publicRepoToReturn[keyOfRepo] as IGenericRepo<T>;
        }


        public IQueryable<T> GetAllIncluding<T>(params Expression<Func<T, object>>[] includes) where T : class
        {
            IQueryable<T> query = _appDbContext.Set<T>();
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            return query;
        }


        public void Commit() => _appDbContext.SaveChanges();

        public void Dispose() => _appDbContext.Dispose();

        public void StartTransaction() => _appDbContext.Database.BeginTransaction();

        public void EndTransaction() => _appDbContext.Database.CommitTransaction();

        public void RollBack() => _appDbContext.Database.RollbackTransaction();
    }


}
