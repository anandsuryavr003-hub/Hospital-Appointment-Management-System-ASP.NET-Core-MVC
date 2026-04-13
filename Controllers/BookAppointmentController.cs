using Microsoft.AspNetCore.Mvc;
using Core_Project.Models;

namespace Core_Project.Controllers
{
    public class BookAppointmentController : Controller
    {
        DBClass dbobj = new DBClass();
        public IActionResult BookAppointment_Pageload(int id)
        {
            Appointment obj = new Appointment();
            obj.Doctor_ID = id;
            return View(obj);
        }
        [HttpPost]
        public IActionResult BookAppointment_Click(Appointment objcls)
        {
            // TEMP USER ID (replace with session or logged-in user)
            objcls.User_ID = Convert.ToInt32(TempData["User_ID"]);
            TempData.Keep("User_ID");
            TempData.Keep("Logtype");
            ViewBag.Msg = dbobj.BookAppointment(objcls);

            return View("BookAppointment_Pageload",objcls);
        }
    }
}
