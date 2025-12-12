using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Reservations.Areas.SMSA.Controllers
{
    public class HotelRoomsController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/HotelRooms
        public ActionResult HotelRoomsIndex()
        {

            try
            {
                string url = "smsa/HotelRooms/GetAllHotelRooms";
                List<SMSA_HotelRooms_ST> HotelRooms = uclient.GetEntityList<SMSA_HotelRooms_ST>(url);
                return View(HotelRooms);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Hotel Views Setup Api/smsa/HotelRooms/GetAllHotelRoomsIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }


        }
        [HttpGet]
        public ActionResult HotelRooms(decimal Code)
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
                url = "smsa/HotelRooms/GetHotelRoomsById/";
                SMSA_HotelRooms_ST hotelRooms = uclient.GetEntityById<SMSA_HotelRooms_ST>(url, Code);

                return View(hotelRooms);
            }
            return View();
        }
        [HttpPost]
        public ActionResult HotelRooms(SMSA_HotelRooms_ST HotelRooms)
        {

            bool result = false; string strMessage = "";
            try
            {
                if (HotelRooms.HotelRoomId > 0)// Edit
                {
                    string url = "smsa/HotelRooms/UpdateHotelRooms/" + HotelRooms.HotelRoomId;
                    uclient.InsertEntity(url, HotelRooms);
                    result = true; strMessage = "HotelRooms successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {
                    string url = "smsa/HotelRooms/InsertHotelRooms";
                    uclient.InsertEntity(url, HotelRooms);
                    result = true; strMessage = "HotelRooms successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "HotelRooms Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteHotelRooms(decimal Code)
        {


            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("smsa/HotelRooms/DeleteHotelRooms/?Code=" + Code);
                result = true; strMessage = "HotelRooms successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "HotelRooms Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }

        
    }
}