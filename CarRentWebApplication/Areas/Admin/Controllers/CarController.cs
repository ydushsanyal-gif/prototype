using CarRentWebApplication.DataAccess.Repository;
using CarRentWebApplication.DataAccess.Repository.IRepository;
using CarRentWebApplication.Models;
using CarRentWebApplication.Models.VewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CarRentWebApplication.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CarController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public CarController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;

        }
        public IActionResult Index()
        {
            return View();
        }
        #region
        [HttpGet]
        public IActionResult GetAll()
        {
            return Json(new {data=_unitOfWork.Car.GetAll(includeproperties: "Category,Brand") });
        }
        #endregion
        public IActionResult Upsert(int? id)
        {
            CarVM carVM = new CarVM()
            {
                Car = new Car(),
                CategoryList = _unitOfWork.Category.GetAll().Select(ct => new SelectListItem()
                {
                    Text = ct.Name,
                    Value = ct.Id.ToString(),
                }),
                BrandList = _unitOfWork.Brand.GetAll().Select(b => new SelectListItem()
                {
                    Text = b.Name,
                    Value = b.Id.ToString(),
                })
            };
            if (id == null) return View(carVM);
            carVM.Car = _unitOfWork.Car.Get(id.GetValueOrDefault());
            _unitOfWork.Save();
            return View(carVM);
        }
        [HttpPost]
        public IActionResult Upsert(CarVM carVM)
        {
            if (!ModelState.IsValid)
            {
                var webRootpath = _webHostEnvironment.WebRootPath;
                var files = HttpContext.Request.Form.Files;
                if (files.Count() > 0)//saving
                {
                    var filename = Guid.NewGuid().ToString();
                    var extension = Path.GetExtension(files[0].FileName);
                    var uploads = Path.Combine(webRootpath, @"image\Car");
                    //case2
                    if (carVM.Car.Id != 0)//edit only text
                    {
                        var imageexist = _unitOfWork.Car.Get(carVM.Car.Id).Imageurl;
                        carVM.Car.Imageurl = imageexist;

                    }
                    //case3 deleting image
                    if (carVM.Car.Imageurl != null)
                    {
                        var imagepath = Path.Combine(webRootpath, carVM.Car.Imageurl.Trim('\\'));
                        if (System.IO.File.Exists(imagepath))
                        {
                            System.IO.File.Delete(imagepath);
                        }
                    }//image saving in folder
                    using (var filestream = new FileStream(Path.Combine(uploads, filename + extension), FileMode.Create))
                    {
                        files[0].CopyTo(filestream);
                    }
                    carVM.Car.Imageurl = @"\Image\Car\" + filename + extension;//database copy
                }
                else
                {
                    if (carVM.Car.Id != 0)
                    {
                        var imageexist = _unitOfWork.Car.Get(carVM.Car.Id).Imageurl;
                        carVM.Car.Imageurl = imageexist;
                    }
                }
                if (carVM.Car.Id == 0)

                    _unitOfWork.Car.Add(carVM.Car);
                else
                    _unitOfWork.Car.Update(carVM.Car);
                _unitOfWork.Save();
                return RedirectToAction("Index");
            }
            else
            {
                carVM = new CarVM()
                {
                    Car = new Car(),
                    CategoryList = _unitOfWork.Category.GetAll().Select(ct => new SelectListItem()
                    {
                        Text = ct.Name,
                        Value = ct.Id.ToString(),
                    }),
                    BrandList = _unitOfWork.Brand.GetAll().Select(ct1 => new SelectListItem()
                    {
                        Text = ct1.Name,
                        Value = ct1.Id.ToString(),
                    })
                };
                if (carVM.Car.Id != 0)
                {
                    carVM.Car = _unitOfWork.Car.Get(carVM.Car.Id);
                }
                return View(carVM);
            }
        }
    }
}
