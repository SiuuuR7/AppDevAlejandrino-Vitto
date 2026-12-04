using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models; // Imports the Model so the Controller can use UserModel

namespace MyMvcApp.Controllers
{
    // : Controller gives this class superpowers (like the ability to use return View())
    public class UserController : Controller
    {
        // [HttpGet] runs when you simply navigate to the URL (like clicking a link)
        [HttpGet]
        public IActionResult Create()
        {
            // Automatically looks for Views/User/Create.cshtml and sends it to the browser
            return View();
        }

        // [HttpPost] runs ONLY when a form is submitted
        [HttpPost]
        public IActionResult Create(UserModel model) // 'model' catches the form data automatically
        {
            // Check if the user filled out the fields correctly
            if (ModelState.IsValid)
            {
                // If valid, redirect to the Success method, and pass the data along
                return RedirectToAction("Success", model);
            }

            // If invalid, reload the form and pass the data back so the user doesn't have to retype it
            return View(model);
        }

        // This method runs when the user is successfully redirected
        public IActionResult Success(UserModel model)
        {
            // Sends the data to Views/User/Success.cshtml to be displayed
            return View(model);
        }
    }
}