using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MTDMovies.Models
{
    public class Subscription
    {
        [Key]
        public int IDSub { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Days { get; set; }

        public virtual ICollection<UserSubscription> UserSubscriptions { get; set; }

        public Subscription()
        {
            UserSubscriptions = new HashSet<UserSubscription>();
        }
    }
}