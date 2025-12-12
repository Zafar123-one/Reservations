using RMS_Service.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using RMS_Service.Controllers;

namespace RMS_Service.Areas.SMSA.Controllers
{
    public class BookingController : BaseController
    {
        #region Booking (SMSA_Booking_HI)
        public List<Booking> GetAllBooking()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_Booking_HI.Select(x => new Booking()
            {
                BookingId = x.BookingId,
                ResId = x.ResId,
                ConfirmedOn = x.ConfirmedOn,
                ConfirmedBy = x.ConfirmedBy

            }).ToList();            
            return resp;
        }
        public List<V_RESERVATIONS_TR_LIST> GetAllReservationsList()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.V_RESERVATIONS_BOOKING_HIS.Select(x => new V_RESERVATIONS_TR_LIST()
            {
                ResId = x.ResId,
                ResDate = x.ResDate,
                ResType = x.ResType,
                TentativeOn = x.TentativeOn,
                TentativeBy = x.TentativeBy,
                RegistarNo = x.RegistarNo,
                ResBy = x.ResBy,
                SaleAccId = x.SaleAccId,
                SaleAccount = x.SaleAccount,
                FirstName = x.FirstName,
                MiddleName = x.MiddleName,
                LastName = x.LastName,
                RefNo = x.RefNo,
                NationalityId = x.NationalityId,
                Nationality = x.Nationality,
                ContactNo = x.ContactNo,
                Email = x.Email,
                PassportNo = x.PassportNo,
                ExpiryDate = x.ExpiryDate,
                CreatedBy = x.CreatedBy,
                UserCreated = x.UserCreated,
                CreatedOn = x.CreatedOn,
                ModifiedBy = x.ModifiedBy,
                UserModified = x.UserModified,
                ModifiedOn = x.ModifiedOn,
                IsDelete = x.IsDelete,
                ResDtlId = x.ResDtlId,
                Sources = x.Sources,
                AllotmentId = x.AllotmentId,
                CityId = x.CityId,
                City = x.City,
                HotelId = x.HotelId,
                Hotel = x.Hotel,
                HViewId = x.HViewId,
                View_Desc = x.View_Desc,
                RoomTypeId = x.RoomTypeId,
                Room_Desc = x.Room_Desc,
                CheckIn = x.CheckIn,
                CheckOut = x.CheckOut,
                TotalNights = x.TotalNights,
                Rooms = x.Rooms,
                RatePerNight = x.RatePerNight,
                Adult = x.Adult,
                TotalAmount = x.TotalAmount,
                MealTypeId = x.MealTypeId,
                Meal_Desc = x.Meal_Desc,
                MealCount = x.MealCount,
                TotalMeal = x.TotalMeal,
                Discount = x.Discount,
                Commission = x.Commission,
                NetAmount = x.NetAmount,
                FullName = (x.FirstName + " " + x.MiddleName + " " + x.LastName)

            }).ToList();
            return resp;
        }
        public SMSA_Booking_HI GetBookingById(int id)
        {
            var resp = db.SMSA_Booking_HI.Where(x => x.BookingId == id).FirstOrDefault();
            return resp;
        }
        public int InsertBooking(SMSA_Booking_HI Booking)
        {
            try
            {
                db.SMSA_Booking_HI.Add(Booking);
                db.SaveChanges();
                return Booking.BookingId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateBooking(SMSA_Booking_HI Booking)
        {
            try
            {
                db.Entry(Booking).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteBooking(SMSA_Booking_HI Booking, int Code)
        {
            try
            {
                var resq = db.SMSA_Booking_HI.Where(x => x.BookingId == Code).FirstOrDefault();
                if (resq != null)
                {
                    db.Entry(resq).State = EntityState.Deleted;
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        #endregion
    }
}
