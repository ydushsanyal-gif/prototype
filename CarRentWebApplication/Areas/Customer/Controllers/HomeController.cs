using CarRentWebApplication.DataAccess.Repository;
using CarRentWebApplication.DataAccess.Repository.IRepository;
using CarRentWebApplication.Models;
using CarRentWebApplication.Models.VewModels;
using CarRentWebApplication.Models.ViewModels;
using CarRentWebApplication.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System.Diagnostics;
using System.Security.Claims;

namespace CarRentWebApplication.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUnitOfWork _unitofwork;
       

        public HomeController(ILogger<HomeController> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitofwork = unitOfWork;
        }

        public IActionResult Index()
        {
            var produclist = _unitofwork.Car.GetAll(includeproperties: "Category,Brand" );
            return View(produclist);
            
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        
        public IActionResult Details(int id)
        {
            var cartInDb = _unitofwork.Car.FirstOrDefault(x => x.Id == id, includeproperties: "Category,Brand");
            HttpContext.Session.SetInt32("CarId", id);
            if (cartInDb == null) return NotFound();
            var booking = new Booking()
            {

                Car = cartInDb,
                CarId = cartInDb.Id,
            };
            return View(booking);
        }
    }
}
