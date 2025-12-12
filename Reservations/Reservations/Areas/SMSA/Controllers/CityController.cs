using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace Reservations.Areas.SMSA.Controllers
{
    public class CityController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/City    
        public ActionResult CityIndex()
        {

            try
            {
                string url = "smsa/City/GetAllCity";
                List<SMSA_City_ST> City = uclient.GetEntityList<SMSA_City_ST>(url);
                return View(City);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Hotel Views Setup Api/smsa/City/GetAllCityIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }


        }
        [HttpGet]
        public ActionResult City(decimal Code)
        {
            string url = "smsa/Country/GetAllCountry";
            List<SMSA_Country_ST> Country = uclient.GetEntityList<SMSA_Country_ST>(url);
            ViewBag.CountryID = new SelectList(Country, "CountryID", "CountryName");

            if (Code > 0)
            {

                 url = "smsa/City/GetCityById/";

                SMSA_City_ST City = uclient.GetEntityById<SMSA_City_ST>(url, Code);
                ViewBag.CountryID = new SelectList(Country, "CountryID", "CountryName", City.CountryID);
                return View(City);
            }
            return View();
        }
        [HttpPost]
        public ActionResult City(SMSA_City_ST City)
        {

            bool result = false; string strMessage = "";
            try
            {
                if (City.CityID > 0)// Edit
                {
                    string url = "smsa/City/UpdateCity/" + City.CityID;
                    uclient.InsertEntity(url, City);
                    result = true; strMessage = "City successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {
                    string url = "smsa/City/InsertCity";
                    uclient.InsertEntity(url, City);
                    result = true; strMessage = "City successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "City Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteCity(decimal Code)
        {


            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("smsa/City/DeleteCity/?Code=" + Code);
                result = true; strMessage = "City successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "City Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
    }
}
