using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MTDMovies.Models
{
    public class Episode
    {
        [Key]
        public int IDEpisode { get; set; }
        public int IDMovie { get; set; }
        public string Name { get; set; }
        public int EpisodeNumber { get; set; }
        public string VideoUrl { get; set; }

        public virtual Movie Movie { get; set; }
        
    }
}