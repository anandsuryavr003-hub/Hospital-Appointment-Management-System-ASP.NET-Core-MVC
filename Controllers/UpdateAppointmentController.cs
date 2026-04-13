using Core_Project.Models;
using Microsoft.AspNetCore.Mvc;

namespace Core_Project.Controllers
{
    public class UpdateAppointmentController : Controller
    {
        DBClass dbobj = new DBClass();
        public IActionResult UpdateStatus(int appointmentId, string status)
        {
            dbobj.UpdateAppointmentStatus(appointmentId, status);
            return RedirectToAction("DoctorAppointments", "DoctorAppointments");
        }
    }
}
