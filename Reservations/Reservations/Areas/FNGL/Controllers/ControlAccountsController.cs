using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Reservations.Areas.FNGL.Controllers
{
    public class ControlAccountsController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/HotelViews
        public ActionResult ControlAccountsIndex()
        {
            try
            {
                string url = "FNGL/ControlAccounts/GetAllControlAccounts";
                List<FNGL_ControlAccounts_ST> ControlAccounts = uclient.GetEntityList<FNGL_ControlAccounts_ST>(url);
                return View(ControlAccounts);
                //var ControlAccounts = uclient.GetEntityList<FNGL_ControlAccounts_ST>(url);
                //if (ControlAccounts == null || !ControlAccounts.Any())
                //{
                //    // Log or throw for debugging
                //    throw new Exception("No data returned from API.");
                //}
                //return View(ControlAccounts);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "ControlAccounts Views Setup Api/FNGL/ControlAccounts/ControlAccountsIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpGet]
        public ActionResult ControlAccounts(decimal Code)
        {
            string url = "FNGL/MainAccounts/GetAllMainAccounts";
            List<FNGL_MainAccounts_ST> mainAccounts = uclient.GetEntityList<FNGL_MainAccounts_ST>(url);
            ViewBag.MainAccountId = new SelectList(mainAccounts, "MainAccountId", "AccountName"); //AccountName                        

            if (Code > 0)
            {
                url = "FNGL/ControlAccounts/GetControlAccountsById/";
                FNGL_ControlAccounts_ST ControlAccounts = uclient.GetEntityById<FNGL_ControlAccounts_ST>(url, Code);

                ViewBag.MainAccountId = new SelectList(mainAccounts, "MainAccountId", "AccountName", ControlAccounts.MainAccountId); //AccountName
                return View(ControlAccounts);
            }
            return View();
        }
        [HttpPost]
        public ActionResult ControlAccounts(FNGL_ControlAccounts_ST ControlAccounts)
        {
            bool result = false; string strMessage = "";

            try
            {
                if (ControlAccounts.ControlAccountId > 0)// Edit
                {
                    string url = "FNGL/ControlAccounts/UpdateControlAccounts/" + ControlAccounts.ControlAccountId;
                    uclient.InsertEntity(url, ControlAccounts);
                    result = true; strMessage = "ControlAccount successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {
                    string url = "FNGL/ControlAccounts/InsertControlAccounts";
                    uclient.InsertEntity(url, ControlAccounts);
                    result = true; strMessage = "ControlAccounts successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "ControlAccounts Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteControlAccounts(decimal Code)
        {
            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("FNGL/ControlAccounts/DeleteControlAccounts/?Code=" + Code);
                result = true; strMessage = "ControlAccounts successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "ControlAccounts Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }        
    }
}
