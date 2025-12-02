using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MTDMovies.Models
{
    public class Report
    {
        [Key]
        public int IDReport { get; set; }
        public int IDMovie { get; set; }
        public int? IDEpisode { get; set; }
        public int IDUser { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual Movie Movie { get; set; }
        public virtual Episode Episode { get; set; }
        public virtual User User { get; set; }
    }
}