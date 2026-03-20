using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentWebApplication.Models
{
    public class Booking
    {
        public int Id { get; set; }       
        public string ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
        public string Name { get; set; }
        [Required]
        public string Licence { get; set; }
        public int CarId { get; set; }
        public Car Car { get; set; }
        [Required]
        public DateTime StartTime { get; set; }
        [Required]
        public DateTime EndTime { get; set; }
        public bool Appovel { get; set; }
        public string? PaymentId { get; set; }
        
        public double TotalPrice { get; set; }
    }
}
