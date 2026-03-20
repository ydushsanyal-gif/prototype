using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentWebApplication.DataAccess.Repository.IRepository
{
    public interface IUnitOfWork
    {
        ICategoryRepository Category { get; }
        IBrandRepository Brand { get; }
        ICarRepository Car { get; }
        IApplicationRepository ApplicationUser { get; }
        IBookingRepository Booking { get; }
        void Save();
    }
}
