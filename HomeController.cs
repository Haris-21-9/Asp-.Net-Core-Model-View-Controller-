using Microsoft.AspNetCore.Mvc;

namespace BioDataMVC.Controllers
{
    public class HomeController : Controller
    {
        // Default Home Page
        public IActionResult Index()
        {
            return View();
        }

        // Bio Data Page (Your Task 1 Page)
        public IActionResult BioData()
        {
            return View();
        }

        // Student Registration Page
        public IActionResult Registration()
        {
            return View();
        }

        // Handle Registration Form Submission
        [HttpPost]
        public IActionResult Register(string fullname, string fathername, string email, string phone, string cnic, string dob, string gender, string degree, int semester, string address)
        {
            // Here you would typically save the data to a database
            // For now, we'll just show a success message
            
            TempData["SuccessMessage"] = "Registration successful! Your information has been submitted successfully.";
            
            // Redirect back to the registration page to show the success message
            return RedirectToAction("Registration");
        }

        // Optional: Privacy page (auto-generated)
        public IActionResult Privacy()
        {
            return View();
        }
    }
}
