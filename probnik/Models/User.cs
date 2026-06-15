using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace probnik.Models
{
    public class User
    {
        public int UserId { get; set; }
        [MaxLength(100)]
        public string? Role { get; set; }
        [MaxLength(100)]
        public string? FIO { get; set; }
        [MaxLength(100)]
        public string? Login { get; set; }
        [MaxLength(100)]
        public string? Pass { get; set; }
        public ICollection<Order>? Orders { get; set; }
    }
}
