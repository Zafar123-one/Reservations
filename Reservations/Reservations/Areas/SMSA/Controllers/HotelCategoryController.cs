using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace Reservations.Areas.SMSA.Controllers
{
    public class HotelCategoryController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/HotelCategory    
        public ActionResult HotelCategoryIndex()
        {
            try
            {
                string url = "smsa/HotelCategory/GetAllHotelCategory";
                List<SMSA_HotelCategory_ST> HotelCategory = uclient.GetEntityList<SMSA_HotelCategory_ST>(url);
                return View(HotelCategory);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Hotel Views Setup Api/smsa/HotelCategory/GetAllHotelCategoryIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpGet]
        public ActionResult HotelCategory(decimal Code)
        {
            string url = "smsa/Company/GetAllCompany";
            List<SMSA_CompanyMst_ST> company = uclient.GetEntityList< SMSA_CompanyMst_ST>(url);
            ViewBag.CompanyId = new SelectList(company, "CompanyId", "CompanyName");

            if (Code > 0)
            {
                url = "smsa/HotelCategory/GetHotelCategoryById/";
                SMSA_HotelCategory_ST HotelCategory = uclient.GetEntityById<SMSA_HotelCategory_ST>(url, Code);
                ViewBag.CompanyId = new SelectList(company, "CompanyId", "CompanyName", HotelCategory.CompanyId);
                HotelCategory.Active = ((HotelCategory.Active == null) || (HotelCategory.Active == false)) ? false : true;
                return View(HotelCategory);
            }
            return View();
        }
        [HttpPost]
        public ActionResult HotelCategory(SMSA_HotelCategory_ST HotelCategory)
        {
            bool result = false; string strMessage = "";
            try
            {
                HotelCategory.Active = ((HotelCategory.Active == null) || (HotelCategory.Active == false)) ? false : true;

                if (HotelCategory.HCategoryId > 0)// Edit
                {
                    string url = "smsa/HotelCategory/UpdateHotelCategory/" + HotelCategory.HCategoryId;
                    uclient.InsertEntity(url, HotelCategory);
                    result = true; strMessage = "HotelCategory successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {
                    string url = "smsa/HotelCategory/InsertHotelCategory";
                    uclient.InsertEntity(url, HotelCategory);
                    result = true; strMessage = "HotelCategory successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "HotelCategory Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteHotelCategory(decimal Code)
        {
            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("smsa/HotelCategory/DeleteHotelCategory/?Code=" + Code);
                result = true; strMessage = "HotelCategory successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "HotelCategory Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }       
    }
}
