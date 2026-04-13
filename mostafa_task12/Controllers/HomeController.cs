using Microsoft.AspNetCore.Mvc;
using mostafa_task12.Models;
using System.Diagnostics;

namespace mostafa_task12.Controllers
{
 

    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
