using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MTDMovies.Models
{
    public class MovieActor
    {
        [Key]
        public int IDMovieActor { get; set; }
        public int IDMovie { get; set; }
        public int IDActor { get; set; }

        public virtual Movie Movie { get; set; }
        public virtual Actor Actor { get; set; }
    }
}