using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace probnik.Models
{
    public class Tovar
    {
        public int TovarId { get; set; }
        [MaxLength(100)]
        public string? Artikul { get; set; }
        [MaxLength(100)]
        public string? Name { get; set; }
        [MaxLength(100)]
        public string? Unit { get; set; }
        
        public int? Price { get; set; }
        [MaxLength(100)]
        public string? Postavhik { get; set; }
        [MaxLength(100)]
        public string? Manufacturer { get; set; }
        [MaxLength(100)]
        public string? Category { get; set; }
        
        public int? Discount { get; set; }
        
        public int? Quantity { get; set; }  
        
        [MaxLength(300)]
        public string? Description { get; set; }
        public string? Photo { get; set; }

        public ICollection<Order>? Orders { get; set; }
    }
}
