using Microsoft.AspNetCore.Mvc;
using MVC_ASS1.Data;
using MVC_ASS1.Models;

namespace MVC_ASS1.Controllers
{
    public class categoriesController : Controller
    { 
        ApplicationDbContext context =new ApplicationDbContext();
        public ViewResult Index()
        {
            var categories = context.Categories;

            return View("Index", categories);
        }


        public ViewResult Details(int id)
        {
            var category = context.Categories.Find(id);

            return View("Details", category);
        }

        public ActionResult Delete(int id)
        {
            var category = context.Categories.Find(id);
            context.Categories.Remove(category);
            context.SaveChanges();
            var categories = context.Categories;

            return View("Index", categories);
        }

        public ViewResult Create()
        {
            return View("Create");
        }

        public ViewResult Store(Category request)
        {
            context.Categories.Add(request);
            context.SaveChanges();

            return View("Create");

        }


    }
}
