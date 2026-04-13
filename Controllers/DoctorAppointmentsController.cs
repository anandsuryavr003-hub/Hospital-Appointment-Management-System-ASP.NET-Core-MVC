using Core_Project.Models;
using Microsoft.AspNetCore.Mvc;

namespace Core_Project.Controllers
{
    public class DoctorAppointmentsController : Controller
    {
        DBClass dbobj = new DBClass();
        public IActionResult DoctorAppointments()
        {
            int doctorId = Convert.ToInt32(TempData["User_ID"]);
            TempData.Keep("User_ID");
            TempData.Keep("Logtype");
            var data = dbobj.GetDoctorAppointments(doctorId);
            return View(data);
        }
        public IActionResult UpdateStatus(int id, string status)
        {
            dbobj.UpdateAppointmentStatus(id, status);
            return RedirectToAction("DoctorAppointments");
        }
    }
}
