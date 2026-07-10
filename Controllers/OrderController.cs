using SM_App.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SM_App.Controllers
{
    public class OrderController : Controller
    {
        // GET: Order
     public StoreManagementDbEntities db = new StoreManagementDbEntities();
        public ActionResult Index()
        {
            var orders = db.Orders.ToList();
            return View(orders);
        }

        public ActionResult Create()
        {
            ViewBag.CustomerID = new SelectList(db.Customers, "CustomerID", "First_Name");
            return View();
        }

        public ActionResult CreateOrder(Order order)
        {
            if (ModelState.IsValid)
            {
                db.Orders.Add(order);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
         
            ViewBag.CustomerID = new SelectList(db.Customers, "CustomerID", "First_Name", order.CustomerID);
            return View("Create", order);
        }

       
         public ActionResult Edit(int? id)
        {

            if (id == null)
            {
                return HttpNotFound();
            }

            Order order = db.Orders.Find(id);

            ViewBag.CustomerID = new SelectList(db.Customers.ToList(), "CustomerID", "First_Name", order.CustomerID);
            return View(order);
        }
        [HttpPost]
        public ActionResult Edit(Order order)
        {
            if (ModelState.IsValid)
            {
                db.Entry(order).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();

                return RedirectToAction("Index");
            }
            ViewBag.CustomerID = new SelectList(
               db.Customers,
               "CustomerID",
               "First_Name",
               order.CustomerID
           );

            return View(order);
        }

       public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            Order order = db.Orders.Find(id);
            if (order == null)
            {
                return HttpNotFound();
            }

            db.Orders.Remove(order);
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}