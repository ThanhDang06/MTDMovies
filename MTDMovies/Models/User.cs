using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MTDMovies.Models
{
    public class User
    {
        [Key]
        public int IDUser { get; set; }
        public string Username { get; set; }

        [Required, MaxLength(200)]
        public string PasswordHash { get; set; }

        [Required, MaxLength(200)]
        public string Salt { get; set; }


        [Required, MaxLength(100)]
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Token { get; set; }

        public int IDRole { get; set; }
        public virtual Role Role { get; set; }

        public virtual ICollection<Payment> Payments { get; set; }  
        public virtual ICollection<Review> Reviews { get; set; }
        public virtual ICollection<Favorite> Favorites { get; set; }
        public virtual ICollection<UserSubscription> UserSubscriptions { get; set; }
        public User()
        {
            Payments = new HashSet<Payment>();
            Reviews = new HashSet<Review>();
            Favorites = new HashSet<Favorite>();
            UserSubscriptions = new HashSet<UserSubscription>();
        }
    }
}