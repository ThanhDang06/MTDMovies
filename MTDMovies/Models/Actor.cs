using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MTDMovies.Models
{
    public class Actor
    {
        [Key]
        public int IDActor { get; set; }
        public string Name { get; set; }
        public string Avatar { get; set; }

        public virtual ICollection<MovieActor> MovieActors { get; set; }
        public Actor()
        {
            MovieActors = new HashSet<MovieActor>();
        }
    }
}