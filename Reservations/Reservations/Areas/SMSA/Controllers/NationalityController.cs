using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Reservations.Areas.SMSA.Controllers
{
    public class NationalityController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/Nationality    
        public ActionResult NationalityIndex()
        {

            try
            {
                string url = "smsa/Nationality/GetAllNationality";
                List<SMSA_Nationality_St> Nationality = uclient.GetEntityList<SMSA_Nationality_St>(url);
                return View(Nationality);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Hotel Views Setup Api/smsa/Nationality/GetAllNationalityIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }


        }
        [HttpGet]
        public ActionResult Nationality(decimal Code)
        {

            if (Code > 0)
            {

                string url = "smsa/Nationality/GetNationalityById/";

                SMSA_Nationality_St Nationality = uclient.GetEntityById<SMSA_Nationality_St>(url, Code);
                return View(Nationality);
            }
            return View();
        }
        [HttpPost]
        public ActionResult Nationality(SMSA_Nationality_St Nationality)
        {

            bool result = false; string strMessage = "";
            try
            {
                if (Nationality.NationalityId > 0)// Edit
                {
                    string url = "smsa/Nationality/UpdateNationality/" + Nationality.NationalityId;
                    uclient.InsertEntity(url, Nationality);
                    result = true; strMessage = "Nationality successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {
                    string url = "smsa/Nationality/InsertNationality";
                    uclient.InsertEntity(url, Nationality);
                    result = true; strMessage = "Nationality successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Nationality Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteNationality(decimal Code)
        {


            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("smsa/Nationality/DeleteNationality/?Code=" + Code);
                result = true; strMessage = "Nationality successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "Nationality Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }



    }
}
