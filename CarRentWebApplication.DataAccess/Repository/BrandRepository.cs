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
    public class BrandRepository:Repository<Brand>,IBrandRepository
    {
        private ApplicationDbContext _context;
        public BrandRepository(ApplicationDbContext context):base(context) 
        {
            _context = context;
        }
    }
}
