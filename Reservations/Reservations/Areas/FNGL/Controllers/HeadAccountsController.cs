using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Reservations.Areas.FNGL.Controllers
{
    public class HeadAccountsController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: FNGL/HeadAccountsViews
        public ActionResult HeadAccountsIndex()
        {
            try
            {
                string url = "FNGL/HeadAccounts/GetAllHeadAccounts";
                List<FNGL_HeadAccounts_ST> HeadAccounts = uclient.GetEntityList<FNGL_HeadAccounts_ST>(url);
                return View(HeadAccounts);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Head Accounts Views Setup Api/FNGL/HeadAccounts/HeadAccountsIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpGet]
        public ActionResult HeadAccounts(decimal Code)
        {           
            if (Code > 0)
            {
                string url = "FNGL/HeadAccounts/GetHeadAccountsById/";
                FNGL_HeadAccounts_ST HeadAccounts = uclient.GetEntityById<FNGL_HeadAccounts_ST>(url, Code);                
                return View(HeadAccounts);
            }
            return View();
        }
        [HttpPost]
        public ActionResult HeadAccounts(FNGL_HeadAccounts_ST HeadAccounts)
        {
            bool result = false; string strMessage = "";

            try
            {
                if (HeadAccounts.ChartOfAccountID > 0)// Edit
                {
                    string url = "FNGL/HeadAccounts/UpdateHeadAccounts/" + HeadAccounts.ChartOfAccountID;
                    uclient.InsertEntity(url, HeadAccounts);
                    result = true; strMessage = "Head Accounts successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {
                    string url = "FNGL/HeadAccounts/InsertHeadAccounts";
                    uclient.InsertEntity(url, HeadAccounts);
                    result = true; strMessage = "Head Accounts successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Head Accounts Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteHeadAccounts(decimal Code)
        {
            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("FNGL/HeadAccounts/DeleteHeadAccounts/?Code=" + Code);
                result = true; strMessage = "Head Accounts successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "Head Accounts Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpGet]
        public ActionResult HeadAccountsLevel(decimal Code)
        {
            List<FNGL_HeadAccounts_FirstLevel> HeadAccountsLevels = new List<FNGL_HeadAccounts_FirstLevel>();
            if (Code > 0)
            {
                string url = "FNGL/HeadAccounts/GetIHeadAccountsFirstLevel?actleveldigit=" + Code;
                HeadAccountsLevels = uclient.GetEntityListByIds<FNGL_HeadAccounts_FirstLevel>(url);
                return PartialView("_HeadActLevel", HeadAccountsLevels);                
            }
            return PartialView("_HeadActLevel", HeadAccountsLevels);
        }        

    }
}
