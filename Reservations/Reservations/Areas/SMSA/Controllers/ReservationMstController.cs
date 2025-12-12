using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Reservations.Areas.SMSA.Controllers
{
    public class ReservationMstController : Controller
    {
        UserServiceModel dbUser = new UserServiceModel();
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/ReservationMst
        public ActionResult Index()
        {
            try
            {
                string url = "smsa/ReservationMst/GetAllReservationMst";
                List<SMSA_ReservationMst_TR> reservationMst = uclient.GetEntityList<SMSA_ReservationMst_TR>(url);
                return View(reservationMst);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Reservation Master Api/SMSA/ReservationMst/Index", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpGet]
        public ActionResult ReservationMst(decimal Code)
        {
            try
            {
                SMSA_ReservationMst_TR reservationMst = new SMSA_ReservationMst_TR();
                reservationMst.ReservationDtl = new List<SMSA_ReservationDtl_TR>();

                double total_amt = 0;

                ViewBag.ResType = new SelectList(new List<Object>
                {
                    new {value = "D", text = "Definite"},new {value = "T", text = "Tentative"},

                }, "value", "text");

                ViewBag.ResBy = new SelectList(new List<Object>
                {
                    new {value = "A", text = "Agent"},new {value = "I", text = "Individual"},

                }, "value", "text");

                ViewBag.Source = commonCon.Sourcetype();

                string url = "SRCC/SalesAccount/GetAllSalesAccount";
                List<SRCC_SalesAccount_ST> sales = uclient.GetEntityList<SRCC_SalesAccount_ST>(url);
                ViewBag.SaleAccId = new SelectList(sales, "SaleAccId", "SaleAccount");

                url = "smsa/Nationality/GetAllNationality";
                List<SMSA_Nationality_St> national = uclient.GetEntityList<SMSA_Nationality_St>(url);
                ViewBag.NationalityId = new SelectList(national, "NationalityId", "Nationality");

                //url = "smsa/HotelAllotmentMst/GetAllAllotmentMst";
                url = "smsa/HotelAllotmentMst/GetAllotmentHotel";
                List<AllotementHotel> allotement = uclient.GetEntityList<AllotementHotel>(url);
                ViewBag.AllotmentId = allotement.ToList();

                url = "smsa/HotelMst/GetAllHotelMst";
                List<SMSA_HotelMst_ST> hotel = uclient.GetEntityList<SMSA_HotelMst_ST>(url);
                ViewBag.HotelId = hotel.ToList();

                url = "smsa/HotelViews/GetAllHotelViews";
                List<SMSA_HotelViews_ST> view = uclient.GetEntityList<SMSA_HotelViews_ST>(url);
                ViewBag.HViewId = view.ToList();

                url = "smsa/MealType/GetAllMealType";
                List<SMSA_MealType_ST> mealType = uclient.GetEntityList<SMSA_MealType_ST>(url);
                ViewBag.MealTypeId = mealType.ToList();

                url = "smsa/RoomType/GetAllRoomType";
                List<SMSA_RoomType_ST> roomType = uclient.GetEntityList<SMSA_RoomType_ST>(url);
                ViewBag.RoomTypeId = roomType.ToList();

                url = "smsa/City/GetAllCity";
                List<SMSA_City_ST> city = uclient.GetEntityList<SMSA_City_ST>(url);
                ViewBag.CityID = city.ToList();

                if (Code > 0)
                {
                    url = "smsa/ReservationMst/GetReservationMstById/";
                    var respReservationMst = uclient.GetEntityById<SMSA_ReservationMst_TR>(url, Code);

                    ViewBag.ResType = new SelectList(new List<Object>
                    {
                        new {value = "D", text = "Definite"},new {value = "T", text = "Tentative"},

                    }, "value", "text", respReservationMst.ResType);

                    ViewBag.ResBy = new SelectList(new List<Object>
                    {
                        new {value = "A", text = "Agent"},new {value = "I", text = "Individual"},

                    }, "value", "text", respReservationMst.ResBy);

                    ViewBag.NationalityId = new SelectList(national, "NationalityId", "Nationality", respReservationMst.NationalityId);
                    ViewBag.SaleAccId = new SelectList(sales, "SaleAccId", "SaleAccount", respReservationMst.SaleAccId);


                    #region Reservation Master (SMSA_HotelAllotmentMst_TR)
                    reservationMst.ResId = respReservationMst.ResId;
                    reservationMst.ResDate = respReservationMst.ResDate;
                    reservationMst.ResType = respReservationMst.ResType;
                    reservationMst.TentativeOn = respReservationMst.TentativeOn;
                    reservationMst.TentativeBy = respReservationMst.TentativeBy;
                    reservationMst.RegistarNo = respReservationMst.RegistarNo;
                    reservationMst.ResBy = respReservationMst.ResBy;
                    reservationMst.SaleAccId = respReservationMst.SaleAccId;
                    reservationMst.FirstName = respReservationMst.FirstName;
                    reservationMst.MiddleName = respReservationMst.MiddleName;
                    reservationMst.LastName = respReservationMst.LastName;
                    reservationMst.RefNo = respReservationMst.RefNo;
                    reservationMst.NationalityId = respReservationMst.NationalityId;
                    reservationMst.ContactNo = respReservationMst.ContactNo;
                    reservationMst.Email = respReservationMst.Email;
                    reservationMst.PassportNo = respReservationMst.PassportNo;
                    reservationMst.ExpiryDate = respReservationMst.ExpiryDate;
                    reservationMst.CreatedBy = respReservationMst.CreatedBy;
                    reservationMst.CreatedOn = respReservationMst.CreatedOn;
                    reservationMst.ModifiedBy = respReservationMst.ModifiedBy;
                    reservationMst.ModifiedOn = respReservationMst.ModifiedOn;
                    //reservationMst.TotalAmount = total_amt;
                    #endregion

                    #region Reservation Detail (SMSA_ReservationDtl_TR)
                    foreach (var item in respReservationMst.ReservationDtl)
                    {

                        reservationMst.ReservationDtl.Add(new SMSA_ReservationDtl_TR
                        {
                            ResDtlId = item.ResDtlId,
                            ResId = item.ResId,
                            Source = item.Source,
                            CityId = item.CityId,
                            HotelId = item.HotelId,
                            HViewId = item.HViewId,
                            RoomTypeId = item.RoomTypeId,
                            CheckIn = item.CheckIn,
                            CheckOut = item.CheckOut,
                            TotalNights = item.TotalNights,
                            Rooms = item.Rooms,
                            RatePerNight = item.RatePerNight,
                            Adult = item.Adult,
                            TotalAmount = item.TotalAmount,
                            MealTypeId = item.MealTypeId,
                            MealCount = item.MealCount,
                            TotalMeal = item.TotalMeal,
                            Discount = item.Discount,
                            Commission = item.Commission,
                            NetAmount = item.NetAmount,
                            AllotmentId = item.AllotmentId

                        });

                        total_amt += Convert.ToDouble(item.NetAmount);
                    }
                    #endregion

                    reservationMst.TotalAmount = total_amt;
                    reservationMst.ReservationDtl.Add(new SMSA_ReservationDtl_TR { ResDtlId = 0 });
                    return PartialView(reservationMst);
                }

                reservationMst.ReservationDtl.Add(new SMSA_ReservationDtl_TR { ResDtlId = 0 });
                return View(reservationMst);
            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Reservation Master/Detail Api/SMSA/ReservationMst/Index", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult ReservationMst(SMSA_ReservationMst_TR reservationMst)
        {
            bool result = false; string strMessage = "";
            try
            {
                if (reservationMst.NationalityId != null)
                {

                    reservationMst.CreatedOn = DateTime.Now;
                    reservationMst.CreatedBy = 1;
                    string url = "smsa/ReservationMst/InsertReservationMstDtl/";
                    uclient.InsertEntity<SMSA_ReservationMst_TR>(url, reservationMst);
                    result = true; strMessage = "Reservation successfully insert";
                }

                return Json(new { success = true, response = strMessage });

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Reservation/Master/Detail Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteReservationMst(decimal Code)
        {
            bool result = false; string strMessage = "";
            try
            {
                if (Code > 0)
                {
                    string url = "smsa/ReservationDtl/GetReservationDtlByResId/";
                    var respReservationDtl = uclient.GetEntityListById<SMSA_ReservationDtl_TR>(url, Code);
                    if (respReservationDtl.Count() > 0)
                    {
                        return Json(new { success = false, response = "Child record is exists." });
                    }

                    url = "smsa/ReservationMst/DeleteReservationMstDtl/?Code=" + Code;
                    var respReservationMst = uclient.DeleteEntity(url);
                    if (respReservationMst != false)
                    {
                        result = true; strMessage = "Reservation successfully delete.";
                        return Json(new { success = true, response = strMessage });
                    }
                }

                return Json(new { success = false, response = "Access denied. Please contact your administrator." });

            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "Reservation/Master/Detail Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteReservationDtl(int Code, int Id)
        {
            bool result = false; string strMessage = "";
            try
            {
                string url = "smsa/ReservationDtl/DeleteReservationDtl/?code=" + Code + "&id=" + Id;
                uclient.DeleteEntity(url);
                result = true; strMessage = "Reservation successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "Reservation/Master/Detail Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult AddRowReservationDtl(SMSA_ReservationMst_TR reservationMst)
        {
            ViewBag.Source = commonCon.Sourcetype();

            string url = "smsa/HotelViews/GetAllHotelViews";
            List<SMSA_HotelViews_ST> view = uclient.GetEntityList<SMSA_HotelViews_ST>(url);
            ViewBag.HViewId = view.ToList();

            url = "smsa/HotelAllotmentMst/GetAllotmentHotel";
            List<AllotementHotel> allotement = uclient.GetEntityList<AllotementHotel>(url);
            ViewBag.AllotmentId = allotement.ToList();

            url = "smsa/HotelMst/GetAllHotelMst";
            List<SMSA_HotelMst_ST> hotel = uclient.GetEntityList<SMSA_HotelMst_ST>(url);
            ViewBag.HotelId = hotel.ToList();

            url = "smsa/MealType/GetAllMealType";
            List<SMSA_MealType_ST> mealType = uclient.GetEntityList<SMSA_MealType_ST>(url);
            ViewBag.MealTypeId = mealType.ToList();

            url = "smsa/RoomType/GetAllRoomType";
            List<SMSA_RoomType_ST> roomType = uclient.GetEntityList<SMSA_RoomType_ST>(url);
            ViewBag.RoomTypeId = roomType.ToList();

            url = "smsa/City/GetAllCity";
            List<SMSA_City_ST> city = uclient.GetEntityList<SMSA_City_ST>(url);
            ViewBag.CityID = city.ToList();

            reservationMst.ReservationDtl.Add(new SMSA_ReservationDtl_TR { ResId = reservationMst.ResId, ResDtlId = 0 });
            return PartialView("_reservationDtl", reservationMst);

        }
        [HttpGet]
        public JsonResult GetMaxPersonMst(int Code)
        {
            string url = "";
            if(Code > 0)
            {
                url = "smsa/RoomType/GetRoomTypeById/";
                var roomType = uclient.GetEntityById<SMSA_RoomType_ST>(url,Code);
                var maxPerson = roomType.MaxPerson;
                return Json(new { MaxPerson = maxPerson }, JsonRequestBehavior.AllowGet);
            }

            return Json(JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetMealAmountMst(int Code)
        {
            string url = "";
            if(Code > 0)
            {
                url = "smsa/MealType/GetMealTypeById/";
                var mealType = uclient.GetEntityById<SMSA_MealType_ST>(url, Code);
                var mealAmount = mealType.Rate;
                return Json(new { MealAmount = mealAmount }, JsonRequestBehavior.AllowGet);
            }

            return Json(JsonRequestBehavior.AllowGet);
        }
    }
}