using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MTDMovies.Models
{
    public class Category
    {
        [Key]
        public int IDCategory { get; set; }
        public string Name { get; set; }

        public virtual ICollection<Movie> Movies { get; set; }

        public Category()
        {
            Movies = new HashSet<Movie>();
        }
    }
}