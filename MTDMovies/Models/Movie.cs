using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MTDMovies.Models
{
    public class Movie
    {
        [Key]
        public int IDMovie { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Poster { get; set; }
        public string Thumbnail { get; set; }
        public string TrailerUrl { get; set; }
        public bool IsSeries { get; set; } 
        public bool IsPremium { get; set; }

        public int IDCategory { get; set; }
        public virtual Category Category { get; set; }

        public virtual ICollection<Episode> Episodes { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
        public virtual ICollection<Favorite> Favorites { get; set; }

        public virtual ICollection<MovieActor> MovieActors { get; set; }
        public virtual ICollection<MovieDirector> MovieDirectors { get; set; }

        public Movie()
        {
            Episodes = new HashSet<Episode>();
            Reviews = new HashSet<Review>();
            Favorites = new HashSet<Favorite>();
            MovieActors = new HashSet<MovieActor>();
            MovieDirectors = new HashSet<MovieDirector>();
        }
    }
}