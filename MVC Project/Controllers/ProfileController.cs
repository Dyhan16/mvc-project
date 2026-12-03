using Microsoft.AspNetCore.Mvc;
using MVC_Project.Models;

namespace MVC_Project.Controllers;

public class ProfileController : Controller
{
    public IActionResult Marvin()
    {
        var model = new ProfileViewModel
        {
            FullName = "Marvin Celzo Barrios",
            Course = "Bachelor of Science in Computer Science",
            School = "Polytechnic University of the Philippines",
            Bio = "✨hello.✨\n" + "Age: 21\n" + "Height: 5\'4\"\n" + "Hobbies: Designing, Art, Computer, Gaming, Event Management",
            ImagePath = "/images/profile-marvin.jpg",
            Skills    = new List<string> { "C#", "C", "Java", "Python", "CSS" },
            ThemeClass = "theme-marvin",
            UseCatFrame = false
        };
        return View("Index", model);
    }

    public IActionResult Hans()
    {
        var model = new ProfileViewModel
        {
            FullName = "Hans Matthew Hermida",
            Course = "Bachelor of Science in Computer Science",
            School = "Polytechnic University of the Philippines",
            Bio = "✨hello.✨\n" + "Age: 20\n" + "Height: 5\'2\"\n" + "Hobbies: Gaming, Game Dev, Digital Art, Playing Instruments, Music Composition",
            ImagePath = "/images/profile-hans.png",
            Skills    = new List<string> { "C", "C#", "Python", "Java", "CSS" }
        };
        return View("Index", model);
    }
}
