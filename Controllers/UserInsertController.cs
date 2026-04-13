using Microsoft.AspNetCore.Mvc;
using Core_Project.Models;

namespace Core_Project.Controllers
{
    public class UserInsertController : Controller
    {
        DBClass dbobj = new DBClass();
        public IActionResult UserInsert_Pageload()
        {
            return View();
        }
        [HttpPost]
        public IActionResult UserInsert_Click(UserInsert objcls)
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
                dbobj.UserInsert(regid, objcls.name, objcls.age, objcls.email, objcls.phone);

                // Insert into Login table
                dbobj.login(regid, objcls.username, objcls.password, "User");

                objcls.message = "User Registered Successfully";

                return View("UserInsert_Pageload", objcls);
            }

            return View("UserInsert_Pageload", objcls);
        }
    }
}
