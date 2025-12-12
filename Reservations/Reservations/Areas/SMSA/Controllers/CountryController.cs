using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Reservations.Areas.SMSA.Controllers
{
    public class CountryController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/Country    
        public ActionResult CountryIndex()
        {

            try
            {
                string url = "smsa/Country/GetAllCountry";
                List<SMSA_Country_ST> Country = uclient.GetEntityList<SMSA_Country_ST>(url);
                return View(Country);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Hotel Views Setup Api/smsa/Country/GetAllCountryIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }


        }
        [HttpGet]
        public ActionResult Country(decimal Code)
        {

            if (Code > 0)
            {

                string url = "smsa/Country/GetCountryById/";

                SMSA_Country_ST Country = uclient.GetEntityById<SMSA_Country_ST>(url, Code);
                return View(Country);
            }
            return View();
        }
        [HttpPost]
        public ActionResult Country(SMSA_Country_ST Country)
        {

            bool result = false; string strMessage = "";
            try
            {
                if (Country.CountryID > 0)// Edit
                {
                    string url = "smsa/Country/UpdateCountry/" + Country.CountryID;
                    uclient.InsertEntity(url, Country);
                    result = true; strMessage = "Country successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {
                    string url = "smsa/Country/InsertCountry";
                    uclient.InsertEntity(url, Country);
                    result = true; strMessage = "Country successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Country Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteCountry(decimal Code)
        {


            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("smsa/Country/DeleteCountry/?Code=" + Code);
                result = true; strMessage = "Country successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "Country Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
    }
}
