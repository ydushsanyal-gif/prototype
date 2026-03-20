using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentWebApplication.Models.VewModels
{
    public class BookingVM
    {
        public Booking Booking { get; set; }
        public Car Car { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
    }
}
