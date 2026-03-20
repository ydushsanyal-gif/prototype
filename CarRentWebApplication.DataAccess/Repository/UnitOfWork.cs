using CarRentWebApplication.Data;
using CarRentWebApplication.DataAccess.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentWebApplication.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Category=new CategoryRepository(_context);
            Brand=new BrandRepository(_context);
            Car=new CarRepository(_context);
            ApplicationUser=new ApplicationUserRepository(_context);
            Booking=new BookingRepositoory(_context);
        }
        public ICategoryRepository Category { private set; get; }

        public IBrandRepository Brand {  private set; get; }

        public ICarRepository Car { private set; get; }

        public IApplicationRepository ApplicationUser { private set; get; }

        public IBookingRepository Booking {  private set; get; }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
