using System.Web.Mvc;

namespace FeedbackManagement.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Student()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Student(FeedbackManagement.Models.Feedback model)
        {
            if (ModelState.IsValid)
            {
                return RedirectToAction("Success");
            }

            return View(model);
        }

        [HttpGet]
        public ActionResult Teacher()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Teacher(FeedbackManagement.Models.Feedback model)
        {
            // The teacher form only contains Name, Email, Rating and Comments.
            // The other properties of the shared Feedback model are [Required],
            // so they are excluded here; otherwise this form could never be valid.
            ModelState.Remove("EnrollmentNumber");
            ModelState.Remove("Department");
            ModelState.Remove("Semester");
            ModelState.Remove("Subject");
            ModelState.Remove("TeacherName");

            if (ModelState.IsValid)
            {
                return RedirectToAction("Success");
            }

            return View(model);
        }

        public ActionResult Success()
        {
            return View();
        }
    }
}
