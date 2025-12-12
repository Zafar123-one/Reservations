using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Reservations.Areas.FNGL.Controllers
{
    public class MainAccountsController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: FNGL/MainAccountsViews
        public ActionResult MainAccountsIndex()
        {
            try
            {
                string url = "FNGL/MainAccounts/GetAllMainAccounts";
                List<FNGL_MainAccounts_ST> MainAccounts = uclient.GetEntityList<FNGL_MainAccounts_ST>(url);
                return View(MainAccounts);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Main Accounts Views Setup Api/FNGL/MainAccounts/MainAccountsIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpGet]
        public ActionResult MainAccounts(decimal Code)
        {
            ViewBag.AccountType = new SelectList(new List<Object>
            {
                new {value = "C", text = "Credit"},new {value = "D", text = "Debit"}
            }, "value", "text");

            if (Code > 0)
            {
                string url = "FNGL/MainAccounts/GetMainAccountsById/";
                FNGL_MainAccounts_ST MainAccounts = uclient.GetEntityById<FNGL_MainAccounts_ST>(url, Code);
                ViewBag.AccountType = new SelectList(new List<Object>
                {
                    new {value = "C", text = "Credit"},new {value = "D", text = "Debit"}
                }, "value", "text", MainAccounts.AccountType);

                return View(MainAccounts);
            }
            return View();
        }
        [HttpPost]
        public ActionResult MainAccounts(FNGL_MainAccounts_ST MainAccounts)
        {
            bool result = false; string strMessage = "";

            if (MainAccounts.AccountType == null)
            {
                MainAccounts.AccountType = ((MainAccounts.AccountType == null) || (MainAccounts.AccountType == "C")) ? "C" : "D";
            }

            try
            {
                if (MainAccounts.MainAccountId > 0)// Edit
                {
                    string url = "FNGL/MainAccounts/UpdateMainAccounts/" + MainAccounts.MainAccountId;                    
                    uclient.InsertEntity(url, MainAccounts);
                    result = true; strMessage = "Main Account successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {
                    string url = "FNGL/MainAccounts/InsertMainAccounts";
                    uclient.InsertEntity(url, MainAccounts);
                    result = true; strMessage = "Main Accounts successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Main Accounts Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteMainAccounts(decimal Code)
        {
            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("FNGL/MainAccounts/DeleteMainAccounts/?Code=" + Code);
                result = true; strMessage = "Main Accounts successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "Main Accounts Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }                
    }
}
