using Microsoft.AspNetCore.Mvc;
using Core_Project.Models;

namespace Core_Project.Controllers
{
    public class DoctorController : Controller
    {
        DBClass dbobj = new DBClass();
        public IActionResult ViewDoctors()
        {
            var data = dbobj.GetDoctors();   
            return View(data);            
        }
    }
}
