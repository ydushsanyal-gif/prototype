using CarRentWebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentWebApplication.DataAccess.Repository.IRepository
{
    public interface IApplicationRepository:IRepository<ApplicationUser>
    {
    }
}
