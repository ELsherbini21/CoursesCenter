using Courses.DataAccessLayer.Models;
using System.Linq.Expressions;

namespace Courses.BussinessLogicLayer.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        void Commit();

        void Dispose();

        public IGenericRepo<T> Repo<T>() where T : BaseEntity;

        public void StartTransaction();

        public void EndTransaction();

        public void RollBack();
        public IQueryable<T> GetAllIncluding<T>(params Expression<Func<T, object>>[] includes) where T : class;

    }
}
