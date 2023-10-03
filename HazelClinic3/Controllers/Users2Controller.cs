using HazelClinic3.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;

namespace HazelClinic3.Controllers
{
    public class Users2Controller : Controller
    {
        private DataContext db = new DataContext();
       




        // GET: Users2
        public ActionResult Index()
        {
            return View(db.Users2.ToList());
        }

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]

        public ActionResult Register(User1 usr)
        {
            if (ModelState.IsValid) 
            {
                db.Users2.Add(usr);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError("", "Some Error Occured!");
            }
            return View(usr);
        }

        public ActionResult Login()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(User1 log)
        {
            const string adminUsername = "admin";
            const string adminPassword = "adminpassword";



            var User1=db.Users2.Where(x => x.Username == log.Username && x.Password == log.Password).Count();
            if (User1 > 0)
            {
                return RedirectToAction("LoggedIn");
            }
            if (log.Username == adminUsername && log.Password == adminPassword)
            {
                // Authenticated successfully, redirect to admin dashboard
                return RedirectToAction("AdminLog");
            }

            else
            {
                return View();
            }
        }

        public ActionResult LoggedIn() 
        {
            return View();
        }


        public ActionResult AdminLog()
        {
            return View();
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User1 client = db.Users2.Find(id);
            if (client == null)
            {
                return HttpNotFound();
            }
            return View(client);
        }

        // POST: Client/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(User1 client)
        {
            if (ModelState.IsValid)
            {
                db.Entry(client).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(client);
        }







    }
}