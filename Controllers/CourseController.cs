using basics.Models;
using Microsoft.AspNetCore.Mvc;

namespace basics.Controllers;

public class CourseController : Controller
{
    public IActionResult Details(int? id)
    {
        if (id == null)
        {
            return Redirect("/course/list");
        }
        var kurs = Repository.GetCourseById(id);
        return View(kurs);
    }

    public IActionResult List()
    {
        return View("CourseList", Repository.Courses);
    }
}
