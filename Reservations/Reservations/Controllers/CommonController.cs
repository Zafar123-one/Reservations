using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Reservations.Models;

namespace Reservations.Controllers
{
    public class CommonController : Controller
    {
        UserServiceModel dbUser = new UserServiceModel();

        public ActionResult _Menu()
        {
            string urlParams = Reservations.decryptURL.decryptURLstring(Request.QueryString["q"].ToString());
            string[] arrQryStr = urlParams.Split('?');

            int User = Convert.ToInt16(arrQryStr[0].Split('=')[1].ToString());
            int OrgId = arrQryStr[1].Split('=')[1].ToString() == "" ? 0 : Convert.ToInt16(arrQryStr[1].Split('=')[1].ToString());
            int CompanyId = arrQryStr[2].Split('=')[1].ToString() == "" ? 0 : Convert.ToInt16(arrQryStr[2].Split('=')[1].ToString());

            var UserAccessTypeIds = dbUser.getUserAccessByUserID(User).Select(x => x.UserTypeId).ToList();
            var UserAccess = dbUser.getAccessByUserTypeByAssignedUserTypes(UserAccessTypeIds.ToArray());// db.HRMS_Access_ST.Where(x => UserAccessTypeIds.Contains(x.HRMS_UserType_ST.UserTypeId)).Select(x => x.aspnet_Roles.RoleName).ToList();
            var roles = UserAccess.Select(x => x.RoleId.ToString()).ToList();
            //var roles = dbUser.getRoles().Select(x => x.RoleId.ToString()).ToList();
            var roleName = dbUser.getRolesbyRoleId(roles.ToArray()).Select(x => x.RoleName).ToList();
            var Menu = dbUser.getMenuList();
            Menu = Menu.Where(x => roleName.Contains(x.RoleName)).ToList();
            //Menu = Menu.ToList();

            return View(Menu);
        }
        public List<SelectListItem> Sourcetype()
        {
            List<SelectListItem> list = new List<SelectListItem>();
            list.Add(new SelectListItem { Text = "Allotement", Value = "A" });
            list.Add(new SelectListItem { Text = "Direct", Value = "D" });
            return list;
        }
    }
}