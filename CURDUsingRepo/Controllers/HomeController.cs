using CURDUsingRepo.Context;
using CURDUsingRepo.Models;
using CURDUsingRepo.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq;

namespace CURDUsingRepo.Controllers
{
    public class HomeController : Controller
    {
        IProduct repo;
        ICategory categoryRepo;
        public HomeController(IProduct repo, ICategory categoryRepo)
        {
            this.repo = repo;
            this.categoryRepo = categoryRepo;
        }   
        public IActionResult Index()
        {
            ViewBag.Categories = new SelectList(this.categoryRepo.GetCategories(), "CategoryID", "CategoryName");
            return View(this.repo.GetProducts());
        }

        public IActionResult SearchByCategory(Int64 CID= 0)
        {
            ViewBag.Categories = new SelectList(this.categoryRepo.GetCategories(), "CategoryID", "CategoryName");
            if (CID == 0)
                return View("Index", this.repo.GetProducts());
            else
            {
                var res = this.repo.GetByCategory(CID);
                return View("Index", res);
            }
        }


        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(this.categoryRepo.GetCategories(),"CategoryID","CategoryName");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            
            this.repo.CreateProduct(product);
            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult Edit(Int64 id)
        {
            var rec= this.repo.GetByProductByID(id);
            ViewBag.Categories = new SelectList(this.categoryRepo.GetCategories(), "CategoryID", "CategoryName");
            return View(rec);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            this.repo.UpdateProduct(product);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(Int64 id)
        {
            this.repo.DeleteProduct(id);
            return RedirectToAction("Index");
        }
    }
}
