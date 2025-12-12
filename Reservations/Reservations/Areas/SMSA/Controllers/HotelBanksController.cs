using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Reservations.Areas.SMSA.Controllers
{
    public class HotelBanksController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/HotelBanks
        public ActionResult HotelBanksIndex()
        {

            try
            {
                string url = "smsa/HotelBanks/GetAllHotelBanks";
                List<SMSA_HotelBanks_ST> HotelBanks = uclient.GetEntityList<SMSA_HotelBanks_ST>(url);
                return View(HotelBanks);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Hotel Views Setup Api/smsa/HotelBanks/GetAllHotelBanksIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }


        }
        [HttpGet]
        public ActionResult HotelBanks(decimal Code)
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
                url = "smsa/HotelBanks/GetHotelBanksById/";
                SMSA_HotelBanks_ST hotelBank = uclient.GetEntityById<SMSA_HotelBanks_ST>(url, Code);

                return View(hotelBank);
            }
            return View();
        }
        [HttpPost]
        public ActionResult HotelBanks(SMSA_HotelBanks_ST HotelBanks)
        {

            bool result = false; string strMessage = "";
            try
            {
                if (HotelBanks.HBankId > 0)// Edit
                {
                    string url = "smsa/HotelBanks/UpdateHotelBanks/" + HotelBanks.HBankId;
                    uclient.InsertEntity(url, HotelBanks);
                    result = true; strMessage = "HotelBanks successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {
                    string url = "smsa/HotelBanks/InsertHotelBanks";
                    uclient.InsertEntity(url, HotelBanks);
                    result = true; strMessage = "HotelBanks successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "HotelBanks Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteHotelBanks(decimal Code)
        {


            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("smsa/HotelBanks/DeleteHotelBanks/?Code=" + Code);
                result = true; strMessage = "HotelBanks successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "HotelBanks Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }

    
    }
}