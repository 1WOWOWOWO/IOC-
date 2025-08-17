using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Database.Interfaces
{
    public interface Repository<T> where T : class
    {
        int Update(T entity);
        int Delete(T entity);
        int Insert(T entity);
        List<T> GetAll();
    }
}
