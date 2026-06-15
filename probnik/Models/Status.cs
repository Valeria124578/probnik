using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace probnik.Models
{
    public class Status
    {
        public int StatusId { get; set; }
        [MaxLength(100)]
        public string? StatusName { get; set; }
        public ICollection<Order>? Orders { get; set; }
    }
}
