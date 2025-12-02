using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MTDMovies.Models
{
    public class Favorite
    {
        [Key]
        public int IDFavorite { get; set; }
        public int IDUser { get; set; }
        public int IDMovie { get; set; }
        public DateTime AddedAt { get; set; }

        public virtual User User { get; set; }
        public virtual Movie Movie { get; set; }
    }
}