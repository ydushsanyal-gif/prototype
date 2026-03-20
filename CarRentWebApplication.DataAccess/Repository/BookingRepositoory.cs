using CarRentWebApplication.Data;
using CarRentWebApplication.DataAccess.Repository.IRepository;
using CarRentWebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentWebApplication.DataAccess.Repository
{
    public class BookingRepositoory:Repository<Booking>,IBookingRepository
    {
        private readonly ApplicationDbContext _context;
        public BookingRepositoory(ApplicationDbContext context):base(context) 
        {
            _context = context;
        }
    }
}
