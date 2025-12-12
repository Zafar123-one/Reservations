using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Reservations.Areas.SMSA.Controllers
{
    public class HotelAllotmentMstController : Controller
    {
        UserServiceModel dbUser = new UserServiceModel();
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/HotelAllotmentMst
        public ActionResult Index()
        {
            try
            {
                string url = "smsa/HotelAllotmentMst/GetAllAllotmentMst";
                List<SMSA_HotelAllotmentMst_TR> hotelAllotmentMst = uclient.GetEntityList<SMSA_HotelAllotmentMst_TR>(url);
                return View(hotelAllotmentMst);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Hotel Allotement Master Api/SMSA/HotelAllotmentMst/Index", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpGet]
        public ActionResult HotelAllotmentMst(decimal Code)
        {
            try
            {
                SMSA_HotelAllotmentMst_TR hotelAllotementMst = new SMSA_HotelAllotmentMst_TR();
                hotelAllotementMst.Active = ((hotelAllotementMst.Active == null) || (hotelAllotementMst.Active == false)) ? false : true;
                hotelAllotementMst.AllotmentDtl = new List<SMSA_HotelAllotmentDtl_TR>();

                string url = "smsa/HotelMst/GetAllHotelMst";
                List<SMSA_HotelMst_ST> hotel = uclient.GetEntityList<SMSA_HotelMst_ST>(url);
                ViewBag.HotelId = new SelectList(hotel, "HotelId", "HotelName");

                url = "SRCC/SalesAccount/GetAllSalesAccount";
                List<SRCC_SalesAccount_ST> sales = uclient.GetEntityList<SRCC_SalesAccount_ST>(url);
                ViewBag.SaleAccId = new SelectList(sales, "SaleAccId", "SaleAccount");

                url = "smsa/HotelViews/GetAllHotelViews";
                List<SMSA_HotelViews_ST> view = uclient.GetEntityList<SMSA_HotelViews_ST>(url);
                ViewBag.HViewId = view.ToList();

                url = "smsa/MealType/GetAllMealType";
                List<SMSA_MealType_ST> mealType = uclient.GetEntityList<SMSA_MealType_ST>(url);
                ViewBag.MealTypeId = mealType.ToList();

                url = "smsa/RoomType/GetAllRoomType";
                List<SMSA_RoomType_ST> roomType = uclient.GetEntityList<SMSA_RoomType_ST>(url);
                ViewBag.RoomTypeId = roomType.ToList();

                if (Code > 0)
                {
                    url = "smsa/HotelAllotmentMst/GetAllotmentMstById/";
                    var respAllotementMst = uclient.GetEntityById<SMSA_HotelAllotmentMst_TR>(url, Code);

                    ViewBag.HotelId = new SelectList(hotel, "HotelId", "HotelName",respAllotementMst.HotelId);
                    ViewBag.SaleAccId = new SelectList(sales, "SaleAccId", "SaleAccount",respAllotementMst.SaleAccId);


                    #region Hotel Allotement Master (SMSA_HotelAllotmentMst_TR)
                    hotelAllotementMst.HotelId = respAllotementMst.HotelId;
                    hotelAllotementMst.AllotmentId = respAllotementMst.AllotmentId;
                    hotelAllotementMst.HotelId = respAllotementMst.HotelId;
                    hotelAllotementMst.SaleAccId = respAllotementMst.SaleAccId;
                    hotelAllotementMst.AllotedRooms = respAllotementMst.AllotedRooms;
                    hotelAllotementMst.Active = respAllotementMst.Active;
                    hotelAllotementMst.EffFrom = respAllotementMst.EffFrom;
                    hotelAllotementMst.EffTo = respAllotementMst.EffTo;
                    hotelAllotementMst.CreatedBy = respAllotementMst.CreatedBy;
                    hotelAllotementMst.CreatedOn = respAllotementMst.CreatedOn;
                    #endregion

                    #region Hotel Rooms (SMSA_HotelRooms_ST)
                    foreach (var item in respAllotementMst.AllotmentDtl)
                    {

                        hotelAllotementMst.AllotmentDtl.Add(new SMSA_HotelAllotmentDtl_TR
                        {
                            AllotmentDtlId = item.AllotmentDtlId,
                            AllotementId = item.AllotementId,
                            Title = item.Title,
                            RoomTypeId = item.RoomTypeId,
                            TotalRooms = item.TotalRooms,
                            ConsumedRooms = item.ConsumedRooms,
                            HViewId = item.HViewId,
                            MealTypeId = item.MealTypeId,
                            MealAmount = item.MealAmount,
                            TotalNights = item.TotalNights,
                            RatePerNight = item.RatePerNight,
                            TotalAmount = item.TotalAmount,
                            NetTotal = item.NetTotal,
                            EffFrom = item.EffFrom,
                            EffTo = item.EffTo,
                            CreatedBy = item.CreatedBy,
                            CreatedOn = item.CreatedOn
                        });
                    }
                    #endregion

                    hotelAllotementMst.AllotmentDtl.Add(new SMSA_HotelAllotmentDtl_TR { AllotmentDtlId = 0 });
                    return PartialView(hotelAllotementMst);
                }

                hotelAllotementMst.AllotmentDtl.Add(new SMSA_HotelAllotmentDtl_TR { AllotmentDtlId = 0 });
                return View(hotelAllotementMst);
            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Hotel Allotement Master/Detail Api/SMSA/HotelMst/HotelMstIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpGet]
        public ActionResult HotelAllotementDtl(SMSA_HotelAllotmentMst_TR hotel)
        {
            string url = "smsa/HotelViews/GetAllHotelViews";
            List<SMSA_HotelViews_ST> view = uclient.GetEntityList<SMSA_HotelViews_ST>(url);
            ViewBag.HViewId = new SelectList(view, "HViewId", "Description");

            url = "smsa/MealType/GetAllMealType";
            List<SMSA_MealType_ST> mealType = uclient.GetEntityList<SMSA_MealType_ST>(url);
            ViewBag.MealTypeId = new SelectList(mealType, "MealTypeId", "Description");

            url = "smsa/RoomType/GetAllRoomType";
            List<SMSA_RoomType_ST> roomType = uclient.GetEntityList<SMSA_RoomType_ST>(url);
            ViewBag.RoomTypeId = new SelectList(roomType, "RoomTypeId", "Description");

            //if (Code > 0)
            //{
            //    var respAllotementDtl = uclient.GetEntityById<SMSA_HotelAllotmentDtl_TR>("smsa/HotelAllotmentDtl/GetAllotmentDtlById/", Code);               
            //    ViewBag.HViewId = new SelectList(view, "HViewId", "Description", respAllotementDtl.HViewId);
            //    ViewBag.MealTypeId = new SelectList(mealType, "MealTypeId", "Description", respAllotementDtl.MealTypeId);
            //    ViewBag.RoomTypeId = new SelectList(roomType, "RoomTypeId", "Description", respAllotementDtl.RoomTypeId);
            //    return View(respAllotementDtl);
            //}

            return View(hotel);
        }
        [HttpPost]
        public ActionResult HotelAllotmentMst(SMSA_HotelAllotmentMst_TR hotelAllotementMst)
        {
            bool result = false; string strMessage = "";
            try
            {
                hotelAllotementMst.Active = ((hotelAllotementMst.Active == null) || (hotelAllotementMst.Active == false)) ? false : true;

                if (hotelAllotementMst.HotelId != null && hotelAllotementMst.SaleAccId != null)
                {
                    
                    hotelAllotementMst.CreatedOn = DateTime.Now;
                    hotelAllotementMst.CreatedBy = 1; //Convert.ToInt32((Session["UserID"].ToString()));
                    string url = "smsa/HotelAllotmentMst/InsertAllotmentMstDtl/";
                    uclient.InsertEntity<SMSA_HotelAllotmentMst_TR>(url, hotelAllotementMst);
                    result = true; strMessage = "Hotel Allotement successfully Insert/Update.";
                }
               
                return Json(new { success = true, response = strMessage });

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "HotelAllotement/Master/Detail Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteHotelAllotmentMst(decimal Code)
        {
            bool result = false; string strMessage = "";
            try
            {
                if (Code > 0)
                {
                    string url = "smsa/HotelAllotmentDtl/GetAllotmentDtlByAllotmentId/";
                    var respAllotmentDtl = uclient.GetEntityListById<SMSA_HotelAllotmentDtl_TR>(url, Code);
                    if (respAllotmentDtl.Count() > 0)
                    {
                        return Json(new { success = false, response = "Child record is exists." });
                    }

                    url = "smsa/HotelAllotmentMst/DeleteAllotmentMstDtl/?Code=" + Code;
                    var respHotelAllotementMst = uclient.DeleteEntity(url);
                    if (respHotelAllotementMst != false)
                    {
                        result = true; strMessage = "Hotel Allotement successfully delete.";
                        return Json(new { success = true, response = strMessage });
                    }
                }

                return Json(new { success = false, response = "Access denied. Please contact your administrator." });

            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "HotelAllotement/Master/Detail Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteHotelAllotmentDtl(int Code, int Id)
        {
            bool result = false; string strMessage = "";
            try
            {
                string url = "smsa/HotelAllotmentDtl/DeleteAllotmentDtl/?code=" + Code + "&id=" + Id;
                uclient.DeleteEntity(url);
                result = true; strMessage = "Hotel Allotement successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "Hotel Allotement Master/Detail Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult AddRowAllotmentDtl(SMSA_HotelAllotmentMst_TR hotelallotement)
        {
            string url = "smsa/HotelViews/GetAllHotelViews";
            List<SMSA_HotelViews_ST> view = uclient.GetEntityList<SMSA_HotelViews_ST>(url);
            ViewBag.HViewId = view.ToList();

            url = "smsa/MealType/GetAllMealType";
            List<SMSA_MealType_ST> mealType = uclient.GetEntityList<SMSA_MealType_ST>(url);
            ViewBag.MealTypeId = mealType.ToList();

            url = "smsa/RoomType/GetAllRoomType";
            List<SMSA_RoomType_ST> roomType = uclient.GetEntityList<SMSA_RoomType_ST>(url);
            ViewBag.RoomTypeId = roomType.ToList();

            hotelallotement.AllotmentDtl.Add(new SMSA_HotelAllotmentDtl_TR  {AllotementId = hotelallotement.AllotmentId,  AllotmentDtlId = 0 });
            return PartialView("_allotementDtl", hotelallotement);

        }
    }
}