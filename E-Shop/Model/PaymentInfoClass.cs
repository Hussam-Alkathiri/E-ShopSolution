using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Shop.Model
{
    public class PaymentInfoClass
    {
        [Key]
        public int PaymentId { get; set; }
        public string PaymentMethod { get; set; }
        public string CardNumber { get; set; }
        public string ExpirationDate { get; set; }
        public string CVV { get; set; }


        // FK
        [ForeignKey(nameof(Customer))]
        public int CustomerId { get; set; }
        public CustomerClass Customer { get; set; }
    }
}
