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
    public class HotelMstController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/HotelMst
        public ActionResult HotelMstIndex()
        {
            try
            {
                string url = "smsa/HotelMst/GetAllHotelMst";
                List<SMSA_HotelMst_ST> hotelMst = uclient.GetEntityList<SMSA_HotelMst_ST>(url);
                return View(hotelMst);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Hotel Master Api/SMSA/HotelMst/HotelMstIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpGet]
        public ActionResult HotelMst(decimal Code)
        {
            try
            {
                SMSA_HotelMst_ST hotelMst = new SMSA_HotelMst_ST();
                hotelMst.HotelRooms = new List<SMSA_HotelRooms_ST>();
                hotelMst.HotelBanks = new List<SMSA_HotelBanks_ST>();
                hotelMst.HotelMeal = new List<SMSA_HotelMeal_ST>();

                string url = "smsa/organization/GetAllOrganization";
                List<SMSA_Organization_ST> organization = uclient.GetEntityList<SMSA_Organization_ST>(url);
                ViewBag.OrgID = new SelectList(organization, "OrgID", "Title"); //Description

                url = "smsa/Company/GetAllCompany";
                List<SMSA_CompanyMst_ST> company = uclient.GetEntityList<SMSA_CompanyMst_ST>(url);
                ViewBag.CompanyId = new SelectList(company, "CompanyId", "CompanyName");

                url = "smsa/HotelCategory/GetAllHotelCategory";
                List<SMSA_HotelCategory_ST> category = uclient.GetEntityList<SMSA_HotelCategory_ST>(url);
                ViewBag.HCategoryId = new SelectList(category, "HCategoryId", "Description");

                url = "smsa/Country/GetAllCountry";
                List<SMSA_Country_ST> country = uclient.GetEntityList<SMSA_Country_ST>(url);
                ViewBag.CountryID = new SelectList(country, "CountryID", "CountryName");

                url = "smsa/City/GetAllCity";
                List<SMSA_City_ST> city = uclient.GetEntityList<SMSA_City_ST>(url);
                ViewBag.CityID = new SelectList(city, "CityID", "CityName");

                url = "smsa/MealType/GetAllMealType";
                List<SMSA_MealType_ST> mealType = uclient.GetEntityList<SMSA_MealType_ST>(url);
                ViewBag.MealTypeId = mealType.ToList();

                url = "smsa/RoomType/GetAllRoomType";
                List<SMSA_RoomType_ST> roomType = uclient.GetEntityList<SMSA_RoomType_ST>(url);
                ViewBag.RoomTypeId = roomType.ToList();
                //ViewBag.RoomTypeId = new SelectList(roomType, "RoomTypeId", "Description");

                url = "smsa/Bank/GetAllBank";
                List<SMSA_Bank_ST> bank = uclient.GetEntityList<SMSA_Bank_ST>(url);
                ViewBag.BankId = bank.ToList();
                //ViewBag.BankId = new SelectList(bank, "BankId", "BankName");

                if (Code > 0)
                {

                    var respHotelMst = uclient.GetEntityById<SMSA_HotelMst_ST>("smsa/HotelMst/GetHotelMstById/", Code);

                    ViewBag.OrgID = new SelectList(organization, "OrgID", "Title", respHotelMst.OrgID);
                    ViewBag.CompanyId = new SelectList(company, "CompanyId", "CompanyName", respHotelMst.CompanyID);
                    ViewBag.HCategoryId = new SelectList(category, "HCategoryId", "Description", respHotelMst.HCategoryId);
                    ViewBag.CountryID = new SelectList(country, "CountryID", "CountryName", respHotelMst.CountryId);
                    ViewBag.CityID = new SelectList(city, "CityID", "CityName", respHotelMst.CityId);


                    #region Hotel Master (SMSA_HotelMst_ST)
                    hotelMst.HotelId = respHotelMst.HotelId;
                    hotelMst.OrgID = respHotelMst.OrgID;
                    hotelMst.CompanyID = respHotelMst.CompanyID;
                    hotelMst.Title = respHotelMst.Title;
                    hotelMst.HotelName = respHotelMst.HotelName;
                    hotelMst.ContactPerson = respHotelMst.ContactPerson;
                    hotelMst.Email = respHotelMst.Email;
                    hotelMst.Address = respHotelMst.Address;
                    hotelMst.CityId = respHotelMst.CityId;
                    hotelMst.CountryId = respHotelMst.CountryId;
                    hotelMst.MobileNo = respHotelMst.MobileNo;
                    hotelMst.PhoneNo = respHotelMst.PhoneNo;
                    hotelMst.HCategoryId = respHotelMst.HCategoryId;
                    hotelMst.TotalFloor = respHotelMst.TotalFloor;
                    hotelMst.TotalRoom = respHotelMst.TotalRoom;
                    hotelMst.CreatedBy = respHotelMst.CreatedBy;
                    hotelMst.CreatedOn = respHotelMst.CreatedOn;
                    #endregion

                    #region Hotel Banks (SMSA_HotelBanks_ST)
                    foreach (var item in respHotelMst.HotelBanks)
                    {

                        hotelMst.HotelBanks.Add(new SMSA_HotelBanks_ST
                        {
                            HBankId = item.HBankId,
                            HotelId = item.HotelId,
                            BankId = item.BankId,
                            AccountNo = item.AccountNo,
                            IBAN = item.IBAN,
                            SwiftCode = item.SwiftCode,
                            Active = item.Active,
                            IsBilling = item.IsBilling,
                        });
                    }
                    #endregion

                    #region Hotel Meal (SMSA_HotelMeal_ST)
                    foreach (var item in respHotelMst.HotelMeal)
                    {

                        hotelMst.HotelMeal.Add(new SMSA_HotelMeal_ST
                        {
                            HMealId = item.HMealId,
                            HotelId = item.HotelId,
                            MealTypeId = item.MealTypeId,
                            Rate = item.Rate,
                            Active = item.Active,
                            EffFrom = item.EffFrom,
                            EffTo = item.EffTo,
                        });
                    }
                    #endregion

                    #region Hotel Rooms (SMSA_HotelRooms_ST)
                    foreach (var item in respHotelMst.HotelRooms)
                    {

                        hotelMst.HotelRooms.Add(new SMSA_HotelRooms_ST
                        {
                            HotelRoomId = item.HotelRoomId,
                            HotelId = item.HotelId,
                            RoomTypeId = item.RoomTypeId,
                            TotalRooms = item.TotalRooms,
                            Rate = item.Rate,
                            Active = item.Active,
                            EffFrom = item.EffFrom,
                            EffTo = item.EffTo,
                        });
                    }
                    #endregion

                    hotelMst.HotelBanks.Add(new SMSA_HotelBanks_ST { HBankId = 0 });
                    hotelMst.HotelMeal.Add(new SMSA_HotelMeal_ST { HMealId = 0 });
                    hotelMst.HotelRooms.Add(new SMSA_HotelRooms_ST { HotelRoomId = 0 });
                    return PartialView(hotelMst);
                }

                hotelMst.HotelBanks.Add(new SMSA_HotelBanks_ST { HBankId = 0 });
                hotelMst.HotelMeal.Add(new SMSA_HotelMeal_ST { HMealId = 0 });
                hotelMst.HotelRooms.Add(new SMSA_HotelRooms_ST { HotelRoomId = 0 });
                return View(hotelMst);
            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Hotel Master/Detail Api/SMSA/HotelMst/HotelMstIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult HotelMst(SMSA_HotelMst_ST hotelMst)
        {
            bool result = false; string strMessage = "";
            try
            {
                hotelMst.CreatedOn = DateTime.Now;
                hotelMst.CreatedBy = Convert.ToInt32((Session["uid"].ToString()));
                uclient.InsertEntity<SMSA_HotelMst_ST>("smsa/HotelMst/InsertHotelMstDtl/", hotelMst);
                result = true; strMessage = "Hotel Master/Detail successfully Insert/Update.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Hotel/Master/Detail Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteHotelMst(decimal Code)
        {
            bool result = false; string strMessage = "";
            try
            {
                if (Code > 0)
                {
                    var respBanks = uclient.GetEntityById<SMSA_HotelBanks_ST>("smsa/HotelBanks/GetHotelBanksByHotelId/", Code);
                    if (respBanks != null)
                    {
                        return Json(new { success = false, response = "Child record is exists." });
                    }

                    var respMeal = uclient.GetEntityById<SMSA_HotelMeal_ST>("smsa/HotelMeal/GetHotelMealByHotelId/", Code);
                    if (respMeal != null)
                    {
                        return Json(new { success = false, response = "Child record is exists." });
                    }

                    var respRooms = uclient.GetEntityById<SMSA_HotelRooms_ST>("smsa/HotelRooms/GetHotelRoomsByHotelId/", Code);
                    if (respRooms != null)
                    {
                        return Json(new { success = false, response = "Child record is exists." });
                    }

                    var respHotelMst = uclient.DeleteEntity("smsa/HotelMst/DeleteHotelMstDtl/?Code=" + Code);
                    if (respHotelMst != false)
                    {
                        result = true; strMessage = "Hotel Master successfully delete.";
                        return Json(new { success = true, response = strMessage });
                    }
                }

                return Json(new { success = false, response = "Access denied. Please contact your administrator." });

            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "Hotel/Master/Detail Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult AddHotelBanks(SMSA_HotelMst_ST hotelMst)
        {
            string url = "smsa/Bank/GetAllBank";
            List<SMSA_Bank_ST> bank = uclient.GetEntityList<SMSA_Bank_ST>(url);
            ViewBag.BankId = bank.ToList();
            //ViewBag.BankId = new SelectList(bank, "BankId", "BankName");

            hotelMst.HotelBanks.Add(new SMSA_HotelBanks_ST() { HBankId = 0 });
            return PartialView("_hotelBank", hotelMst);
        }
        [HttpPost]
        public ActionResult AddHotelMeal(SMSA_HotelMst_ST hotelMst)
        {
            string url = "smsa/MealType/GetAllMealType";
            List<SMSA_MealType_ST> mealType = uclient.GetEntityList<SMSA_MealType_ST>(url);
            ViewBag.MealTypeId = mealType.ToList();
            //ViewBag.MealTypeId = new SelectList(mealType, "MealTypeId", "Description");

            hotelMst.HotelMeal.Add(new SMSA_HotelMeal_ST() { HMealId = 0 });
            return PartialView("_hotelMeal", hotelMst);
        }
        [HttpPost]
        public ActionResult AddHotelRooms(SMSA_HotelMst_ST hotelMst)
        {
            string url = "smsa/RoomType/GetAllRoomType";
            List<SMSA_RoomType_ST> roomType = uclient.GetEntityList<SMSA_RoomType_ST>(url);
            ViewBag.RoomTypeId = roomType.ToList();
            //ViewBag.RoomTypeId = new SelectList(roomType, "RoomTypeId", "Description");

            hotelMst.HotelRooms.Add(new SMSA_HotelRooms_ST() { HotelRoomId = 0 });
            return PartialView("_hotelRoom", hotelMst);
        }
        public JsonResult GetddlCityMst(decimal Code)
        {
            bool result = false; string strMessage = "";
            try
            {
                string url = "smsa/City/GetCityListById/";
                List<SMSA_City_ST> cityMst = uclient.GetEntityListById<SMSA_City_ST>(url, Code);
                return Json(new { data = cityMst, success = true, response = strMessage }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "City Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
    }
}