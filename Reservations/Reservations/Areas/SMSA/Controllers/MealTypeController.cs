using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.Mvc;

namespace Reservations.Areas.SMSA.Controllers
{
    public class MealTypeController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/MealType    
        public ActionResult MealTypeIndex()
        {
            try
            {
                string url = "smsa/MealType/GetAllMealType";
                List<SMSA_MealType_ST> mealType = uclient.GetEntityList<SMSA_MealType_ST>(url);
                return View(mealType);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Hotel Views Setup Api/smsa/MealType/GetAllMealTypeIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }

           
        }
        [HttpGet]
        public ActionResult MealType(decimal Code)
        {
            string url = "smsa/organization/GetAllOrganization";
            List<SMSA_Organization_ST> organization = uclient.GetEntityList<SMSA_Organization_ST>(url);
            ViewBag.OrgID = new SelectList(organization, "OrgID", "Title"); //Description

            url = "smsa/Company/GetAllCompany";
            List<SMSA_CompanyMst_ST> company = uclient.GetEntityList<SMSA_CompanyMst_ST>(url);
            ViewBag.CompanyId = new SelectList(company, "CompanyId", "CompanyName");

            url = "smsa/HotelMst/GetAllHotelMst";
            List<SMSA_HotelMst_ST> hotel = uclient.GetEntityList<SMSA_HotelMst_ST>(url);
            ViewBag.HotelId = new SelectList(hotel, "HotelId", "HotelName");

            if (Code > 0)
            {
                url = "smsa/MealType/GetMealTypeById/";
                SMSA_MealType_ST mealType = uclient.GetEntityById<SMSA_MealType_ST>(url, Code);
                ViewBag.OrgID = new SelectList(organization, "OrgID", "Title", mealType.OrgID); 
                ViewBag.CompanyId = new SelectList(company, "CompanyId", "CompanyName", mealType.CompanyID);
                ViewBag.HotelId = new SelectList(hotel, "HotelId", "HotelName", mealType.HotelId);
                mealType.Active = ((mealType.Active == null) || (mealType.Active == false)) ? false : true;
                return View(mealType);
            }
            return View();
        }
        [HttpPost]
        public ActionResult MealType(SMSA_MealType_ST mealType)
        {
           
            bool result = false; string strMessage = "";
            try
            {
                mealType.Active = ((mealType.Active == null) || (mealType.Active == false)) ? false : true;

                if (mealType.MealTypeId > 0)// Edit
                {                    
                    string url = "smsa/MealType/UpdateMealType/" + mealType.MealTypeId;
                    uclient.InsertEntity(url, mealType);
                    result = true; strMessage = "Meal Type successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {
                    string url = "smsa/MealType/InsertMealType";
                    uclient.InsertEntity(url, mealType);
                    result = true; strMessage = "Meal Type successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Meal Type Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteMealType(decimal Code)
        {
            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("smsa/MealType/DeleteMealType/?Code=" + Code);
                result = true; strMessage = "Meal Type successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Meal Type Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }

        public ActionResult GetCompanyMst(decimal Code)
        {
            bool result = false; string strMessage = "";
            try
            {
                string url = "smsa/Company/GetCompanyListById/";
                List<SMSA_CompanyMst_ST> companyMst = uclient.GetEntityListById<SMSA_CompanyMst_ST>(url, Code);
                ViewBag.CompanyId = new SelectList(companyMst, "CompanyId", "CompanyName");
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Meal Type Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }

        public JsonResult GetddlCompanyMst(decimal Code)
        {
            bool result = false; string strMessage = "";
            try
            {
                string url = "smsa/Company/GetCompanyListById/";
                List<SMSA_CompanyMst_ST> companyMst = uclient.GetEntityListById<SMSA_CompanyMst_ST>(url, Code);
                return Json(new { data = companyMst, success = true, response = strMessage }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "CompanyMst Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }

        public JsonResult GetddlHotelMst(decimal Code)
        {
            bool result = false; string strMessage = "";
            try
            {
                string url = "smsa/HotelMst/GetHotelListById/";
                List<SMSA_HotelMst_ST> hotelMst = uclient.GetEntityListById<SMSA_HotelMst_ST>(url, Code);
                return Json(new { data = hotelMst, success = true, response = strMessage }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "HotelMst Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }

    }
}