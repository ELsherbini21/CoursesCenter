using Courses.DataAccessLayer.Models;
using System.Linq.Expressions;

namespace Courses.BussinessLogicLayer.Interfaces
{
    public interface IGenericRepo<T> where T : BaseEntity
    {
        IEnumerable<T> GetAll();

        T GetById(int id);

        void Add(T entity);

        void Update(T entity);

        void Delete(T entity);

        public IQueryable<T> GetAllIncluding(params Expression<Func<T, object>>[] includes);


    }


}

