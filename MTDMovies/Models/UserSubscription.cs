using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MTDMovies.Models
{
    public class UserSubscription
    {
        [Key]
        public int IDUserSub { get; set; }
        public int IDUser { get; set; }
        public int IDSub { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public virtual User User { get; set; }
        public virtual Subscription Subscription { get; set; }
    }
}