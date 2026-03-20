using CarRentWebApplication.DataAccess.Repository.IRepository;
using CarRentWebApplication.Models;
using Microsoft.AspNetCore.Mvc;

namespace CarRentWebApplication.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BrandController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public BrandController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;   
        }
        public IActionResult Index()
        {
            return View();
        }
        #region APIs
        [HttpGet]
        public IActionResult GetAll() 
        {
            return Json(new { data = _unitOfWork.Brand.GetAll() });

        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var categorylist = _unitOfWork.Brand.Get(id);
            if (categorylist == null)
            {
                return Json(new { success = false, message = "something went wrong while deleting data" });
            }
            _unitOfWork.Brand.Remove(id);
            _unitOfWork.Save();
            return Json(new { success = true, message = "data deleted successfully" });
        }
        #endregion
        public IActionResult Upsert(int? id)
        {
            Brand brand = new Brand();
            if (id == null) return View(brand);
            brand = _unitOfWork.Brand.Get(id.GetValueOrDefault());
            if (brand == null) return NotFound();
            return View(brand);
        }
        [HttpPost]
        public IActionResult Upsert(Brand brand)
        {
            if(brand == null) return NotFound();
            if(!ModelState.IsValid) return View(brand);
            if(brand.Id == 0)
                _unitOfWork.Brand.Add(brand);
            else
                _unitOfWork.Brand.Update(brand);
            _unitOfWork.Save();
            return RedirectToAction("Index");
        }
    }
}
