using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MTDMovies.Models
{
    public class MovieDirector
    {
        [Key]
        public int IDMovieDirector { get; set; }
        public int IDMovie { get; set; }
        public int IDDirector { get; set; }

        public virtual Movie Movie { get; set; }
        public virtual Director Director { get; set; }
    }
}