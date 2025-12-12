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
    public class HotelAllotmentDtlController : ApiController
    {
        RVSEntities db = new RVSEntities();
        #region Hotel Allotment Detail (SMSA_HotelAllotmentDtl_TR)
        public List<AllotmentDtl> GetAllAllotmentDtl()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_HotelAllotmentDtl_TR.Select(x => new AllotmentDtl()
            {
                AllotmentDtlId = x.AllotmentDtlId,
                AllotementId = x.AllotementId,
                Title = x.Title,
                RoomTypeId = x.RoomTypeId,
                TotalRooms = x.TotalRooms,
                ConsumedRooms = x.ConsumedRooms,
                HViewId = x.HViewId,
                MealTypeId = x.MealTypeId,
                MealAmount = x.MealAmount,
                TotalNights = x.TotalNights,
                RatePerNight = x.RatePerNight,
                TotalAmount = x.TotalAmount,
                NetTotal = x.NetTotal,
                EffFrom = x.EffFrom,
                EffTo = x.EffTo,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn

            }).ToList();
            return resp;
        }
        public SMSA_HotelAllotmentDtl_TR GetAllotmentDtlById(int id)
        {
            var resp = db.SMSA_HotelAllotmentDtl_TR.Where(x => x.AllotmentDtlId == id).FirstOrDefault();
            return resp;
        }
        public List<SMSA_HotelAllotmentDtl_TR> GetAllotmentDtlByAllotmentId(int id)
        {
            var resp = db.SMSA_HotelAllotmentDtl_TR.Where(x => x.AllotementId == id).ToList();
            return resp;
        }
        public void DeleteAllotmentDtl(SMSA_HotelAllotmentDtl_TR HotelRooms, int code, int id)
        {
            try
            {
                decimal? AllotementMst_ = 0;
                decimal? AllotementDtl_ = 0;
                var respAllotementDtl = db.SMSA_HotelAllotmentDtl_TR.Where(x => x.AllotmentDtlId == code && x.AllotementId == id).FirstOrDefault();
                if (respAllotementDtl != null)
                {
                    AllotementDtl_ = respAllotementDtl.AllotmentDtlId;
                    AllotementMst_ = respAllotementDtl.AllotementId;
                    db.SMSA_HotelAllotmentDtl_TR.Remove(respAllotementDtl);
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
