using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace Reservations.Areas.SMSA.Controllers
{
    public class BankController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/MealType    
        public ActionResult BankIndex()
        {
            try
            {
                string url = "smsa/Bank/GetAllBank";
                List<SMSA_Bank_ST> Bank = uclient.GetEntityList<SMSA_Bank_ST>(url);
                return View(Bank);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Bank Setup Api/SMSA/Bank/BankIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
            
        }
        [HttpGet]
        public ActionResult Bank(decimal Code)
        {
            if (Code > 0)
            {

                string url = "smsa/Bank/GetBankById/";

                SMSA_Bank_ST Bank = uclient.GetEntityById<SMSA_Bank_ST>(url, Code);
                return View(Bank);
            }
            return View();
           
        }
        [HttpPost]
        public ActionResult Bank(SMSA_Bank_ST Bank)
        {

            bool result = false; string strMessage = "";
            try
            {
                if (Bank.BankId > 0)// Edit
                {
                    string url = "smsa/Bank/UpdateBank/" + Bank.BankId;
                    uclient.InsertEntity(url, Bank);
                    result = true; strMessage = "Bank Type successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {
                    string url = "smsa/Bank/InsertBank";
                    uclient.InsertEntity(url, Bank);
                    result = true; strMessage = "Bank Type successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Bank Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }

           
        }
        [HttpPost]
        public ActionResult DeleteBank(decimal Code)
        {

          

            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("smsa/Bank/DeleteBank/?Code="+ Code);
                result = true; strMessage = "Bank successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "Bank Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
    }
}
