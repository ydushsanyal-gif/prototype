using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentWebApplication.Models
{
    public class Car
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Name")]
        public string Name { get; set; }
        [Required]
        [Display(Name = "Discription")]
        public string Discription { get; set; }
        [Required]
        [Display(Name ="Fule Type")]
        public string Fule {  get; set; }
        [Required]
        [Display(Name ="Transmission")]
        public string Transmission {  get; set; }
        [Required]
        [Display(Name ="Day-Price")]
        public int DailyPrice { get; set; }
        [Required]
        [Display(Name ="Week-Price")]
        public int WeekPrice { get; set; }
        [Required]
        [Display(Name = "Image url")]
        public string Imageurl { get; set; }
        [Display(Name ="Category")]
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        [Display(Name = "Brand")]
        public int BrandId {  get; set; }
        public Brand Brand { get; set; }
    }
}
