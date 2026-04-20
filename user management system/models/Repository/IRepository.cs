using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace user_management_system.models.Repository
{
    public interface repositoy<TEntity>
    {
        IList<TEntity> view();
        void Add(TEntity entity);
        void Delete(int id, TEntity entity);
        void Update(int id, TEntity entity);
        TEntity Find(int id);
    }
}
