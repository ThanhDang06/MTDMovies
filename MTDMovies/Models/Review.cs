using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MTDMovies.Models
{
    public class Review
    {
        [Key]
        public int IDReview { get; set; }
        public int IDMovie { get; set; }
        public int IDUser { get; set; }
        public int Rating { get; set; } // 1–5 sao
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual Movie Movie { get; set; }
        public virtual User User { get; set; }
    }
}