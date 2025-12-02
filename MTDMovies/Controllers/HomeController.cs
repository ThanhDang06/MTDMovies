using MTDMovies.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MTDMovies.Models;

namespace MTDMovies.Controllers
{
    public class HomeController : Controller
    {
        private MTDMovie db = new MTDMovie();
        // GET: Home
        public ActionResult Index()
        {
           var latestMovies = db.Movies
                                 .Include("Category")
                                 .OrderByDescending(m => m.IDMovie)
                                 .Take(8)
                                 .ToList();
            return View(latestMovies);
        }
    }
}