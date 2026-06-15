using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace probnik.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int? TovarId { get; set; }
        public Tovar? Tovar { get; set; }
        public int? Count { get; set; }
        public DateTime? DateOrder { get; set; }
        public DateTime? DateDostavki { get; set; }
        public int? PunktId { get; set; }
        public Punkt? Punkt { get; set; }
        public int? UserId { get; set; }
        public User? User { get; set; }
        public int? Code { get; set; }
        public int? StatusId { get; set; }
        public Status? Status { get; set; }

    }
}
