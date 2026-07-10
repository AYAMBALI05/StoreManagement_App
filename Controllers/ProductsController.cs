using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.Mvc;
using Microsoft.Ajax.Utilities;
using SM_App.Models;

namespace SM_App.Controllers
{
    public class ProductsController : Controller
    {
        // GET: Products
       private StoreManagementDbEntities db = new StoreManagementDbEntities();
        public ActionResult Index()
        {
            //fetches data from the database and sends it to the view
            var products = db.Products.ToList();
            return View(products);
        }

        public ActionResult Create()
        {
            //sends data to the view
            //Create a viewbag to hold the category data from the database
            ViewBag.CategoryId = new SelectList(db.Categories, "CategoryID", "Category_Name");
            return View();
        }

        public ActionResult CreateProduct(Product product) //this method will receive the data from the view and save it to the database
        {
            if (ModelState.IsValid)
            {
                db.Products.Add(product);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            
            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "Category_Name", product.CategoryID);
            return View("Create", product);
        }

        public ActionResult Edit(int? id) //this method will receive the id of the product to be edited and fetch the data from the database and send it to the view
        {

            if (id == null)
            {
                return HttpNotFound();//if the id is null, return a 404 error
            }

            Product product = db.Products.Find(id);//fetch the product from the database using the id

            ViewBag.CategoryID = new SelectList(db.Categories.ToList(), "CategoryID", "Category_Name", product.CategoryID);
            return View(product);
        }
        [HttpPost]
        public ActionResult Edit(Product product)//this method will receive the data from the view and update it to the database
        {
            if (ModelState.IsValid)//if the model state is valid, update the product in the database
            {
                db.Entry(product).State = System.Data.Entity.EntityState.Modified;//update the product in the database

                db.SaveChanges();//save the changes to the database

                return RedirectToAction("Index");//redirect to the index action
            }
             ViewBag.CategoryID = new SelectList(
                db.Categories,
                "CategoryID",
                "Category_Name",
                product.CategoryID
            );

            return View(product);
        }

        public ActionResult Delete(int? id)//this method will receive the id of the product to be deleted and fetch the data from the database and send it to the view
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }

            db.Products.Remove(product);
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}