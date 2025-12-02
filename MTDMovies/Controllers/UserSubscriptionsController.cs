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
    public class UserSubscriptionsController : Controller
    {
        private MTDMovie db = new MTDMovie();

        // GET: UserSubscriptions
        public ActionResult Index()
        {
            var userSubscriptions = db.UserSubscriptions.Include(u => u.Subscription).Include(u => u.User);
            return View(userSubscriptions.ToList());
        }

        // GET: UserSubscriptions/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UserSubscription userSubscription = db.UserSubscriptions.Find(id);
            if (userSubscription == null)
            {
                return HttpNotFound();
            }
            return View(userSubscription);
        }

        // GET: UserSubscriptions/Create
        public ActionResult Create()
        {
            ViewBag.IDSub = new SelectList(db.Subscriptions, "IDSub", "Name");
            ViewBag.IDUser = new SelectList(db.Users, "IDUser", "Username");
            return View();
        }

        // POST: UserSubscriptions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IDUserSub,IDUser,IDSub,StartDate,EndDate")] UserSubscription userSubscription)
        {
            if (ModelState.IsValid)
            {
                db.UserSubscriptions.Add(userSubscription);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.IDSub = new SelectList(db.Subscriptions, "IDSub", "Name", userSubscription.IDSub);
            ViewBag.IDUser = new SelectList(db.Users, "IDUser", "Username", userSubscription.IDUser);
            return View(userSubscription);
        }

        // GET: UserSubscriptions/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UserSubscription userSubscription = db.UserSubscriptions.Find(id);
            if (userSubscription == null)
            {
                return HttpNotFound();
            }
            ViewBag.IDSub = new SelectList(db.Subscriptions, "IDSub", "Name", userSubscription.IDSub);
            ViewBag.IDUser = new SelectList(db.Users, "IDUser", "Username", userSubscription.IDUser);
            return View(userSubscription);
        }

        // POST: UserSubscriptions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IDUserSub,IDUser,IDSub,StartDate,EndDate")] UserSubscription userSubscription)
        {
            if (ModelState.IsValid)
            {
                db.Entry(userSubscription).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.IDSub = new SelectList(db.Subscriptions, "IDSub", "Name", userSubscription.IDSub);
            ViewBag.IDUser = new SelectList(db.Users, "IDUser", "Username", userSubscription.IDUser);
            return View(userSubscription);
        }

        // GET: UserSubscriptions/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UserSubscription userSubscription = db.UserSubscriptions.Find(id);
            if (userSubscription == null)
            {
                return HttpNotFound();
            }
            return View(userSubscription);
        }

        // POST: UserSubscriptions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            UserSubscription userSubscription = db.UserSubscriptions.Find(id);
            db.UserSubscriptions.Remove(userSubscription);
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
