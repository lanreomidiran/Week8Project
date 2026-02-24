using Microsoft.AspNetCore.Mvc;
using Week8Project.Models;

namespace Week8Project.Controllers
{
    public class EnrollmentController : Controller
    {
        static List<Student> enrolledStudents = new();

        public IActionResult Enroll()
        {
            ViewBag.CourseList = Student.CourseOptions;
            return View();
        }

        [HttpPost]
        public IActionResult Enroll(Student student)
        {
            ViewBag.CourseList = Student.CourseOptions;
            if (!ModelState.IsValid)
            {
                return View(student);
            }

            enrolledStudents.Add(student);
            TempData["Success"] = "Student enrolled successfully";
            return RedirectToAction("List");
        }

        public IActionResult List()
        {
            ViewBag.SuccessMessage = TempData["success"];
            return View(enrolledStudents);

        }
    }
}
