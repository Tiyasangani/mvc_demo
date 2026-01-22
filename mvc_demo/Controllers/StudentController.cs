using mvc_demo.DAL;
using mvc_demo.Models;
using System.Web.Mvc;

namespace mvc_demo.Controllers
{
    public class StudentController : Controller
    {
        STUDENTDB db = new STUDENTDB();

        // ✅ GET: Update Student (SAFE)
        public ActionResult UpdateStudent(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("ErrorPage");
            }

            Student s = db.GetStudentById(id.Value);

            if (s == null)
            {
                return RedirectToAction("ErrorPage");
            }

            return View(s);
        }

        // ✅ POST: Update Student
        [HttpPost]
        public ActionResult UpdateStudent(Student s)
        {
            if (ModelState.IsValid)
            {
                db.UpdateStudent(s);
                ViewBag.Message = "Student Updated Successfully!";
            }
            return View(s);
        }

        // Simple error page
        public ActionResult ErrorPage()
        {
            return Content("Invalid Student ID");
        }
    }
}
