using CarRentWebApplication.DataAccess.Migrations;
using CarRentWebApplication.DataAccess.Repository.IRepository;
using CarRentWebApplication.Models;
using CarRentWebApplication.Models.VewModels;
using CarRentWebApplication.Utility;
using Microsoft.AspNetCore.Mvc;
using Stripe;

namespace CarRentWebApplication.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class AllOrderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly StripeSettings _stripeSettings; // Assuming StripeSettings is a class

        public AllOrderController(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _stripeSettings = _configuration.GetSection("StripeSettings").Get<StripeSettings>();
        }

        public IActionResult Index()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account", new { area = "Identity" });
            }
            var booking = _unitOfWork.Booking.GetAll(includeproperties: "ApplicationUser,Car");
            return View(booking);
        }
        //#region API's
        //public IActionResult GetAll()
        //{
        //    //var booking = _unitOfWork.Booking.GetAll(includeproperties: "ApplicationUser,Car");
        //    //ViewBag.StripePublicKey = "pk_test_51PCLVDFeIllhlYF7rGQP6KBkK7yJgfwxA7MEWJiSJtv5vjbCbX5FZXTDYlVAp1kw3CiPrtMwYhncCMdoZyqby35Z00RU9zJ1o1";
        //    //return Json(new { data =booking,ViewBag.StripePublicKey });
        //}
        //#endregion
        [HttpPost]
        public IActionResult Pay(int id, string stripeToken, string stripeEmail, int amount)
        {
            // Set up Stripe configuration
            StripeConfiguration.SetApiKey(_stripeSettings.Secretkey);

            // Create a charge options object
            var myCharge = new ChargeCreateOptions
            {
                Amount = amount,
                Currency = "USD",
                ReceiptEmail = stripeEmail,
                Description = "Sample Charge",
                Source = stripeToken,
                Capture = true
            };

            // Create a charge service
            var chargeService = new ChargeService();

            // Create the charge using the charge service
            Charge stripeCharge = chargeService.Create(myCharge);

            // Get the payment ID from the created charge
            string paymentId = stripeCharge.Id;

            // Check if payment was successful
            bool paymentSuccessful = stripeCharge.Status == "succeeded";

            // Update the booking in the database with the payment ID and approval status
           
            var booking = _unitOfWork.Booking.Get(id);
            if (booking != null)
            {
                booking.PaymentId = paymentId; // Set payment ID
                booking.Appovel = paymentSuccessful; // Set approval status based on payment success
                _unitOfWork.Booking.Update(booking);
                _unitOfWork.Save();
            }

            // Redirect to the booking confirmation page
            return RedirectToAction("BookingConfirmation", new {  payid = paymentId });
        }

        public IActionResult BookingConfirmation(string payid)
        {
            ViewBag.Payid = payid;
            return View();
        }



    }
}
