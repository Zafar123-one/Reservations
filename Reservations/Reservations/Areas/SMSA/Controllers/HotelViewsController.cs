using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Reservations.Areas.SMSA.Controllers
{
    public class HotelViewsController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/HotelViews
        public ActionResult HotelViewsIndex()
        {

            try
            {
                string url = "smsa/HotelViews/GetAllHotelViews";
                List<SMSA_HotelViews_ST> HotelViews = uclient.GetEntityList<SMSA_HotelViews_ST>(url);
                return View(HotelViews);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Hotel Views Setup Api/smsa/HotelViews/GetAllHotelViewsIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }


        }
        [HttpGet]
        public ActionResult HotelViews(decimal Code)
        {
            //List<SMSA_CompanyMst_ST> company = uclient.ListCompanyMst("smsa/Company/GetAllCompany");
            string url = "smsa/Company/GetAllCompany";
            List<SMSA_CompanyMst_ST> company = uclient.GetEntityList<SMSA_CompanyMst_ST>(url);
            ViewBag.CompanyId = new SelectList(company, "CompanyId", "CompanyName");
            if (Code > 0)
            {
                url = "smsa/HotelViews/GetHotelViewsById/";
                SMSA_HotelViews_ST viewHotel = uclient.GetEntityById<SMSA_HotelViews_ST>(url, Code);

               
                ViewBag.CompanyId = new SelectList(company, "CompanyId", "CompanyName", viewHotel.CompanyId);
                return View(viewHotel);
            }
            return View();
        }
        [HttpPost]
        public ActionResult HotelViews(SMSA_HotelViews_ST HotelViews)
        {

            bool result = false; string strMessage = "";
            try
            {
                if (HotelViews.HViewId > 0)// Edit
                {
                    string url = "smsa/HotelViews/UpdateHotelViews/" + HotelViews.HViewId;
                    uclient.InsertEntity(url, HotelViews);
                    result = true; strMessage = "HotelViews successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {
                    string url = "smsa/HotelViews/InsertHotelViews";
                    uclient.InsertEntity(url, HotelViews);
                    result = true; strMessage = "HotelViews successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "HotelViews Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteHotelViews(decimal Code)
        {


            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("smsa/HotelViews/DeleteHotelViews/?Code=" + Code);
                result = true; strMessage = "HotelViews successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "HotelViews Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }



       
    }
}