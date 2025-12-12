using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace Reservations.Areas.SMSA.Controllers
{
    public class BookingController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/Booking    
        public ActionResult BookingIndex()
        {
            try
            {
                string url = "smsa/Booking/GetAllBooking";
                List<SMSA_Booking_HI> Booking = uclient.GetEntityList<SMSA_Booking_HI>(url);
                
                //string url = "smsa/Booking/GetAllReservationsList";
                //List<V_RESERVATIONS_TR> Booking = uclient.GetEntityList<V_RESERVATIONS_TR>(url);
                
                return View(Booking);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Booking Setup Api/SMSA/Booking/BookingIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
            
        }
        public ActionResult BookingHIList()
        {
            try
            {
                string url = "smsa/Booking/GetAllReservationsList";
                List<V_RESERVATIONS_TR> Booking = uclient.GetEntityList<V_RESERVATIONS_TR>(url);
                return View(Booking);
            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Booking Setup Api/SMSA/Booking/BookingIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }

        }
        [HttpGet]
        public ActionResult Booking(decimal Code)
        {
            if (Code > 0)
            {
                string url = "smsa/Booking/GetBookingById/";
                SMSA_Booking_HI Booking = uclient.GetEntityById<SMSA_Booking_HI>(url, Code);
                return View(Booking);
            }
            return View();
           
        }
        [HttpPost]
        public ActionResult Booking(SMSA_Booking_HIS Booking, SMSA_ReservationMst_TR Reservation)
        {

            bool result = false; string strMessage = "";
            try
            {
                if (Booking.BookingId > 0)// Edit
                {
                    string url = "smsa/Booking/UpdateBooking/" + Booking.BookingId;
                    Booking.ConfirmedOn = DateTime.Now;
                    Booking.ConfirmedBy = Convert.ToInt32(Session["uid"].ToString());
                    uclient.InsertEntity(url, Booking);
                    result = true; strMessage = "Booking successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {
                    string url = "smsa/Booking/InsertBooking";
                    Booking.ConfirmedOn = DateTime.Now;
                    Booking.ConfirmedBy = Convert.ToInt32(Session["uid"].ToString());
                    uclient.InsertEntity(url, Booking);

                    url = "smsa/ReservationMst/UpdateReservationMst/" + Reservation.ResId;
                    Reservation.ModifiedOn = DateTime.Now;
                    Reservation.ModifiedBy = Convert.ToInt32(Session["uid"].ToString());
                    uclient.InsertEntity(url, Reservation);
                    result = true; strMessage = "Booking successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Booking Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
           
        }
        [HttpPost]
        public ActionResult DeleteBooking(decimal Code)
        {         
            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("smsa/Booking/DeleteBooking/?Code=" + Code);
                result = true; strMessage = "Booking successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "Booking Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
    }
}
