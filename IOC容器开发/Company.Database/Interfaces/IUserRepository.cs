using Company.Database.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Database.Interfaces
{
    public interface IUserRepository : Repository<User>
    {
    }
}
