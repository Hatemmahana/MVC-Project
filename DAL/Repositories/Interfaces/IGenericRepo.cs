using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories.Interfaces
{
    public interface IGenericRepo<TEntity> where TEntity : Base
    {
       
        int Add(TEntity entity);
        int Update(TEntity entity);
        int Remove(TEntity entity);
        TEntity? GetByID(int id);
        IEnumerable<TEntity> GetAll( bool withTracking = false);

    }
}
