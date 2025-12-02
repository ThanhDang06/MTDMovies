using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MTDMovies.Models
{
    public class Payment
    {
        [Key]
        public int IDPayment { get; set; }
        public int IDUser { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; } // VNPay – Momo – PayPal…
        public DateTime CreatedAt { get; set; }
        public string TransactionId { get; set; }

        public virtual User User { get; set; }
        public int IDSub { get; set; }
        public virtual Subscription Subscription { get; set; }
    }
}