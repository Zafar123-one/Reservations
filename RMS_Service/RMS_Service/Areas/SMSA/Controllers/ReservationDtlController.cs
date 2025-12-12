using RMS_Service.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace RMS_Service.Areas.SMSA.Controllers
{
    public class ReservationDtlController : ApiController
    {
        RVSEntities db = new RVSEntities();
        #region Reservation Detail (SMSA_ReservationDtl_TR)
        public List<ReservationDtl> GetAllReservationDtl()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_ReservationDtl_TR.Select(x => new ReservationDtl()
            {
                ResDtlId = x.ResDtlId,
                ResId = x.ResId,
                Source = x.Source,
                CityId = x.CityId,
                HotelId = x.HotelId,
                HViewId = x.HViewId,
                RoomTypeId = x.RoomTypeId,
                CheckIn = x.CheckIn,
                CheckOut = x.CheckOut,
                TotalNights = x.TotalNights,
                Rooms = x.Rooms,
                RatePerNight = x.RatePerNight,
                Adult = x.Adult,
                TotalAmount = x.TotalAmount,
                MealTypeId = x.MealTypeId,
                MealCount = x.MealCount,
                TotalMeal = x.TotalMeal,
                Discount = x.Discount,
                Commission = x.Commission,
                NetAmount = x.NetAmount,
                AllotmentId = x.AllotmentId

            }).ToList();
            return resp;
        }
        public SMSA_ReservationDtl_TR GetReservationDtlById(int id)
        {
            var resp = db.SMSA_ReservationDtl_TR.Where(x => x.ResDtlId == id).FirstOrDefault();
            return resp;
        }
        public List<SMSA_ReservationDtl_TR> GetReservationDtlByResId(int id)
        {
            var resp = db.SMSA_ReservationDtl_TR.Where(x => x.ResId == id).ToList();
            return resp;
        }
        public void DeleteReservationDtl(SMSA_ReservationDtl_TR Reservation, int code, int id)
        {
            try
            {
                decimal? ReservationMst_ = 0;
                decimal? ReservationDtl_ = 0;
                var respReservationDtl = db.SMSA_ReservationDtl_TR.Where(x => x.ResDtlId == code && x.ResId == id).FirstOrDefault();
                if (respReservationDtl != null)
                {
                    ReservationDtl_ = respReservationDtl.ResDtlId;
                    ReservationMst_ = respReservationDtl.ResId;
                    db.SMSA_ReservationDtl_TR.Remove(respReservationDtl);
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
