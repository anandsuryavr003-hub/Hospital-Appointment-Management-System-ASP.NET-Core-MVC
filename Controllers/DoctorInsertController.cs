using Microsoft.AspNetCore.Mvc;
using Core_Project.Models;

namespace Core_Project.Controllers
{
    public class DoctorInsertController : Controller
    {
        DBClass dbobj = new DBClass();
        public IActionResult DoctorInsert_Pageload()
        {
            return View();
        }
        [HttpPost]
        public IActionResult DoctorInsert_Click(DoctorInsert objcls)
        {
            if (ModelState.IsValid)
            {
                // Get max id
                var getmaxid = dbobj.MaxIdLogin();
                int mid = Convert.ToInt32(getmaxid);

                int regid = 0;

                if (mid == 0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }

                // Insert into Doctor table
                dbobj.DoctorInsert(regid, objcls.docname, objcls.speciality, objcls.experience, objcls.contact);

                // Insert into Login table
                dbobj.login(regid, objcls.username, objcls.password, "Doctor");

                objcls.message = "Doctor Registered Successfully";

                return View("DoctorInsert_Pageload", objcls);
            }

            return View("DoctorInsert_Pageload", objcls);
        }
    }
}
