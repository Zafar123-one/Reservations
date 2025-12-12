using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Reservations.Areas.FNGL.Controllers
{
    public class AccountsController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: FNGL/AccountsViews
        public ActionResult AccountsIndex()
        {
            try
            {
                string url = "fngl/Accounts/GetAllAccounts";
                List<FNGL_Accounts_ST> Accounts = uclient.GetEntityList<FNGL_Accounts_ST>(url);
                return View(Accounts);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Accounts Views Setup Api/FNGL/Accounts/AccountsIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpGet]
        public ActionResult Accounts(decimal Code)
        {
            string url = "FNGL/MainAccounts/GetAllMainAccounts";
            List<FNGL_MainAccounts_ST> controlAccount = uclient.GetEntityList<FNGL_MainAccounts_ST>(url);
            ViewBag.MainAccountId = new SelectList(controlAccount, "MainAccountId", "AccountName"); //AccountName            

            url = "FNGL/SubAccounts/GetAllSubAccounts";
            List<FNGL_SubAccounts_ST> subAccount = uclient.GetEntityList<FNGL_SubAccounts_ST>(url);
            ViewBag.SubAccountId = new SelectList(subAccount, "SubAccountId", "SubActName"); //SubActName

            url = "FNGL/Accounts/GetRunningBalance";
            decimal mainBalance = uclient.GetEntityRunningBalance(url);
            ViewBag.MainBalance = mainBalance;

            ViewBag.AccountType = new SelectList(new List<Object>
            {
                new {value = "C", text = "Credit"},new {value = "D", text = "Debit"}
            }, "value", "text");

            if (Code > 0)
            {
                url = "FNGL/Accounts/GetAccountsById/";
                FNGL_Accounts_ST Accounts = uclient.GetEntityById<FNGL_Accounts_ST>(url, Code);

                ViewBag.MainAccountId = new SelectList(controlAccount, "MainAccountId", "AccountName", Accounts.MainAccountId); //AccountName            
                ViewBag.SubAccountId = new SelectList(subAccount, "SubAccountId", "SubActName", Accounts.SubAccountId); //SubActName
                return View(Accounts);
            }
            return View();
        }
        [HttpPost]
        public ActionResult Accounts(FNGL_Accounts_ST Accounts)
        {
            bool result = false; string strMessage = "";

            try
            {
                if (Accounts.AccountId > 0)// Edit
                {                    
                    string url = "FNGL/Accounts/UpdateAccounts/" + Accounts.AccountId;
                    uclient.InsertEntity(url, Accounts);
                    result = true; strMessage = "Accounts successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {
                    Accounts.Balance = Accounts.Balance + (Accounts.Debit - Accounts.Credit);
                    Accounts.Balance = Math.Abs(Accounts.Balance.Value);
                    string url = "FNGL/Accounts/InsertAccounts";
                    uclient.InsertEntity(url, Accounts);
                    result = true; strMessage = "Accounts successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Accounts Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteAccounts(decimal Code)
        {
            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("FNGL/Accounts/DeleteAccounts/?Code=" + Code);
                result = true; strMessage = "Accounts successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "Accounts Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }        
    }
}
