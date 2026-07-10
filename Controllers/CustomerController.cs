using SM_App.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace SM_App.Controllers
{
    public class CustomerController : Controller
    {
       
            // GET: Order
            public StoreManagementDbEntities db = new StoreManagementDbEntities();
            public ActionResult Index()
            {
                var customers = db.Customers.ToList();
                return View(customers);
            }

            public ActionResult Create()
            {
                return View();
            }

        [ValidateAntiForgeryToken]
        public ActionResult CreateCustomer(Customer customer)
        {
            if (ModelState.IsValid)
            {
                db.Customers.Add(customer);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View("Create", customer);
        }


       public ActionResult Edit(int? id)
            {

                if (id == null)
                {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                }

            Customer customer = db.Customers.Find(id);

               // ViewBag.CustomerID = new SelectList(db.Customers.ToList(), "CustomerID", "First_Name", customer.CustomerID);
                return View(customer);
            }
            [HttpPost]
            public ActionResult Edit(Customer customer)
            {
                if (ModelState.IsValid)
                {
                    db.Entry(customer).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();

                    return RedirectToAction("Index");
                }
                /*ViewBag.CustomerID = new SelectList(
                   db.Customers,
                   "CustomerID",
                   "First_Name",
                   customer.CustomerID
               );*/

                return View(customer);
            }

            public ActionResult Delete(int? id)
            {
                if (id == null)
                {
                    return HttpNotFound();
                }

                Customer customer = db.Customers.Find(id);
                if (customer == null)
                {
                    return HttpNotFound();
                }

                db.Customers.Remove(customer);
                db.SaveChanges();

                return RedirectToAction("Index");
            }
        }
}