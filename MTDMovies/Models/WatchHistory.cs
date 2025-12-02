using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MTDMovies.Models
{
    public class WatchHistory
    {
        [Key]
        public int IDWatch { get; set; }
        public int IDUser { get; set; }
        public int IDMovie { get; set; }
        public int? IDEpisode { get; set; }
        public DateTime WatchedAt { get; set; }

        public virtual User User { get; set; }
        public virtual Movie Movie { get; set; }
        public virtual Episode Episode { get; set; }
    }
}