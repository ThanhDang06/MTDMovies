using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using MTDMovies.Models;

namespace MTDMovies.Controllers
{
    public class WatchHistoriesController : Controller
    {
        private MTDMovie db = new MTDMovie();

        // GET: WatchHistories
        public ActionResult Index()
        {
            var watchHistories = db.WatchHistories.Include(w => w.Episode).Include(w => w.Movie).Include(w => w.User);
            return View(watchHistories.ToList());
        }

        // GET: WatchHistories/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            WatchHistory watchHistory = db.WatchHistories.Find(id);
            if (watchHistory == null)
            {
                return HttpNotFound();
            }
            return View(watchHistory);
        }

        // GET: WatchHistories/Create
        public ActionResult Create()
        {
            ViewBag.IDEpisode = new SelectList(db.Episodes, "IDEpisode", "Name");
            ViewBag.IDMovie = new SelectList(db.Movies, "IDMovie", "Title");
            ViewBag.IDUser = new SelectList(db.Users, "IDUser", "Username");
            return View();
        }

        // POST: WatchHistories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IDWatch,IDUser,IDMovie,IDEpisode,WatchedAt")] WatchHistory watchHistory)
        {
            if (ModelState.IsValid)
            {
                db.WatchHistories.Add(watchHistory);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.IDEpisode = new SelectList(db.Episodes, "IDEpisode", "Name", watchHistory.IDEpisode);
            ViewBag.IDMovie = new SelectList(db.Movies, "IDMovie", "Title", watchHistory.IDMovie);
            ViewBag.IDUser = new SelectList(db.Users, "IDUser", "Username", watchHistory.IDUser);
            return View(watchHistory);
        }

        // GET: WatchHistories/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            WatchHistory watchHistory = db.WatchHistories.Find(id);
            if (watchHistory == null)
            {
                return HttpNotFound();
            }
            ViewBag.IDEpisode = new SelectList(db.Episodes, "IDEpisode", "Name", watchHistory.IDEpisode);
            ViewBag.IDMovie = new SelectList(db.Movies, "IDMovie", "Title", watchHistory.IDMovie);
            ViewBag.IDUser = new SelectList(db.Users, "IDUser", "Username", watchHistory.IDUser);
            return View(watchHistory);
        }

        // POST: WatchHistories/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IDWatch,IDUser,IDMovie,IDEpisode,WatchedAt")] WatchHistory watchHistory)
        {
            if (ModelState.IsValid)
            {
                db.Entry(watchHistory).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.IDEpisode = new SelectList(db.Episodes, "IDEpisode", "Name", watchHistory.IDEpisode);
            ViewBag.IDMovie = new SelectList(db.Movies, "IDMovie", "Title", watchHistory.IDMovie);
            ViewBag.IDUser = new SelectList(db.Users, "IDUser", "Username", watchHistory.IDUser);
            return View(watchHistory);
        }

        // GET: WatchHistories/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            WatchHistory watchHistory = db.WatchHistories.Find(id);
            if (watchHistory == null)
            {
                return HttpNotFound();
            }
            return View(watchHistory);
        }

        // POST: WatchHistories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            WatchHistory watchHistory = db.WatchHistories.Find(id);
            db.WatchHistories.Remove(watchHistory);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
