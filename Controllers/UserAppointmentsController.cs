using Microsoft.AspNetCore.Mvc;
using Core_Project.Models;

namespace Core_Project.Controllers
{
    public class UserAppointmentsController : Controller
    {
        DBClass dbobj = new DBClass();
        public IActionResult MyAppointments()
        {
            int userId = Convert.ToInt32(TempData["User_ID"]);
            TempData.Keep("User_ID");

            var data = dbobj.GetUserAppointmentsFull(userId);
            return View(data);
        }
    }
}
