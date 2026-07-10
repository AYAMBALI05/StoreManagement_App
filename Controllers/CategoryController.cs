using SM_App.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SM_App.Controllers
{
    public class CategoryController : Controller
    {
        // GET: Category
        public StoreManagementDbEntities db = new StoreManagementDbEntities();
        public ActionResult Index()
        {
            var categories = db.Categories.ToList();
            return View(categories);
        }

        public ActionResult Create()
        {
            //ViewBag.CustomerID = new SelectList(db.Customers, "CustomerID", "First_Name");
            return View();
        }

        public ActionResult CreateCategory(Category category)
        {
            if (ModelState.IsValid)
            {
                db.Categories.Add(category);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            //ViewBag.CustomerID = new SelectList(db.Customers, "CustomerID", "First_Name", order.CustomerID);
            return View("Create", category);
        }


        public ActionResult Edit(int? id)
        {

            if (id == null)
            {
                return HttpNotFound();
            }

            Category category = db.Categories.Find(id);

            //ViewBag.CustomerID = new SelectList(db.Customers.ToList(), "CustomerID", "First_Name", order.CustomerID);
            return View(category);
        }
        [HttpPost]
        public ActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                db.Entry(category).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();

                return RedirectToAction("Index");
            }
           /*ViewBag.CustomerID = new SelectList(
               db.Customers,
               "CustomerID",
               "First_Name",
               category.CategoryID
           );*/

            return View(category);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            Category category = db.Categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }

            db.Categories.Remove(category);
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}