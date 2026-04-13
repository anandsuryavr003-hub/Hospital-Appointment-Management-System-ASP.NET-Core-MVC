using Microsoft.AspNetCore.Mvc;
using Core_Project.Models;

namespace Core_Project.Controllers
{
    public class LoginController : Controller
    {
        DBClass dbobj = new DBClass();
        public IActionResult Login_Pageload()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login_Click(Login clsobj)
        {
            if (ModelState.IsValid)
            {
                int count = dbobj.logincount(clsobj);

                if (count == 1)
                {
                    int uid = dbobj.loginid(clsobj);

                    string logtype = dbobj.logintype(clsobj);

                    TempData["User_ID"] = uid;
                    TempData["Logtype"] = logtype;

                    if (logtype == "Doctor")
                    {
                        return RedirectToAction("DoctorAppointments", "DoctorAppointments");
                    }
                    else if (logtype == "User")
                    {
                        return RedirectToAction("ViewDoctors", "Doctor");
                    }
                }

                clsobj.message = "Invalid Login";
                return View("Login_Pageload", clsobj);
            }

            clsobj.message = "Invalid Login";
            return View("Login_Pageload", clsobj);
        }
    }
}
