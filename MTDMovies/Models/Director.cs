using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MTDMovies.Models
{
    public class Director
    {
        [Key]
        public int IDDirector { get; set; }
        public string Name { get; set; }

        public virtual ICollection<MovieDirector> MovieDirectors { get; set; }
        public Director()
        {
            MovieDirectors = new HashSet<MovieDirector>();
        }
    }
}