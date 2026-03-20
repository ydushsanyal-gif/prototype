using CarRentWebApplication.DataAccess.Repository;
using CarRentWebApplication.DataAccess.Repository.IRepository;
using CarRentWebApplication.Models;
using CarRentWebApplication.Models.VewModels;
using CarRentWebApplication.Utility;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

//using Microsoft.Extensions.Options;
//using Stripe;
using System.Security.Claims;

namespace CarRentWebApplication.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class BookingController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly StripeSettings _stripeSettings; // Assuming StripeSettings is a class

        public BookingController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index(int? CarID)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account", new { area = "Identity" });
            }
            var claimIdentity = (ClaimsIdentity)User.Identity;
            CarID = HttpContext.Session.GetInt32("CarId");

            var userId = claimIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var cartInDb = _unitOfWork.Car.FirstOrDefault(x => x.Id == CarID, includeproperties: "Category,Brand");
            var ApplicationUser = _unitOfWork.ApplicationUser.FirstOrDefault(a => a.Id == userId);

            var bookingVm = new BookingVM()
            {
                Car=cartInDb,
                Booking = new Booking() { 
                CarId = cartInDb.Id,
                ApplicationUserId=ApplicationUser.Id,
              }  
            };

            return View(bookingVm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(BookingVM bookingVM)
        {
            var existingBooking = _unitOfWork.Booking.FirstOrDefault(b => b.CarId == bookingVM.Booking.CarId);

            if (existingBooking != null)
            {
                // If a booking already exists for the user, return a BadRequest result
                return BadRequest(JsonConvert.SerializeObject(new { errorMessage = "This Car already in booking List." }));

            }
            var booking = new Booking()
            {
                ApplicationUserId = bookingVM.Booking.ApplicationUserId,
                Name = bookingVM.Booking.Name,
                Licence = bookingVM.Booking.Licence,
                CarId = bookingVM.Booking.CarId,
                StartTime = bookingVM.Booking.StartTime,
                EndTime = bookingVM.Booking.EndTime,
                Appovel = bookingVM.Booking.Appovel,
                TotalPrice = bookingVM.Booking.TotalPrice,

            };
            _unitOfWork.Booking.Add(booking);
            _unitOfWork.Save();

            return RedirectToAction("Index", "Home");
        }
    }
}
