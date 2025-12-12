using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Reservations.Areas.SMSA.Controllers
{
    public class HotelMealController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/HotelMeal
        public ActionResult HotelMealIndex()
        {

            try
            {
                string url = "smsa/HotelMeal/GetAllHotelMeal";
                List<SMSA_HotelMeal_ST> HotelMeal = uclient.GetEntityList<SMSA_HotelMeal_ST>(url);
                return View(HotelMeal);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Hotel Views Setup Api/smsa/HotelMeal/GetAllHotelMealIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }


        }
        [HttpGet]
        public ActionResult HotelMeal(decimal Code)
        {
            var url = "smsa/HotelCategory/GetAllHotelCategory";
            List<SMSA_HotelCategory_ST> category = uclient.GetEntityList<SMSA_HotelCategory_ST>(url);
            ViewBag.HCategoryId = new SelectList(category, "HCategoryId", "Description");

            url = "smsa/Country/GetAllCountry";
            List<SMSA_Country_ST> country = uclient.GetEntityList<SMSA_Country_ST>(url);
            ViewBag.CountryID = new SelectList(country, "CountryID", "CountryName");


            url = "smsa/City/GetAllCity";
            List<SMSA_City_ST> city = uclient.GetEntityList<SMSA_City_ST>(url);
            ViewBag.CityID = new SelectList(city, "CityID", "CityName");


            if (Code > 0)
            {
                url = "smsa/HotelMeal/GetHotelMealById/";
                SMSA_HotelMeal_ST hotelMeal = uclient.GetEntityById<SMSA_HotelMeal_ST>(url, Code);

                return View(hotelMeal);
            }
            return View();
        }
        [HttpPost]
        public ActionResult HotelMeal(SMSA_HotelMeal_ST HotelMeal)
        {

            bool result = false; string strMessage = "";
            try
            {
                if (HotelMeal.HMealId > 0)// Edit
                {
                    string url = "smsa/HotelMeal/UpdateHotelMeal/" + HotelMeal.HMealId;
                    uclient.InsertEntity(url, HotelMeal);
                    result = true; strMessage = "HotelMeal successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {
                    string url = "smsa/HotelMeal/InsertHotelMeal";
                    uclient.InsertEntity(url, HotelMeal);
                    result = true; strMessage = "HotelMeal successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "HotelMeal Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteHotelMeal(decimal Code)
        {


            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("smsa/HotelMeal/DeleteHotelMeal/?Code=" + Code);
                result = true; strMessage = "HotelMeal successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "HotelMeal Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }

       
    }
}