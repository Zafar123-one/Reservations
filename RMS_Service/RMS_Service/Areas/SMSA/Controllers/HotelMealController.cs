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
    public class HotelMealController : ApiController
    {
        RVSEntities db = new RVSEntities();
        #region HotelMeal (SMSA_HotelMeal_ST)
        public List<HotelMeal> GetAllHotelMeal()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_HotelMeal_ST.Select(x => new HotelMeal()
            {
                HMealId = x.HMealId,
                HotelId = x.HotelId,
                MealTypeId = x.MealTypeId,
                Rate = x.Rate,
                Active = x.Active,
                EffFrom = x.EffFrom,
                EffTo = x.EffTo

            }).ToList();
            return resp;
        }
        public SMSA_HotelMeal_ST GetHotelMealById(int id)
        {
            var resp = db.SMSA_HotelMeal_ST.Where(x => x.HMealId == id).FirstOrDefault();
            return resp;
        }
        public List<SMSA_HotelMeal_ST> GetHotelMealByHotelId(int id)
        {
            var resp = db.SMSA_HotelMeal_ST.Where(x => x.HotelId == id).ToList();
            return resp;
        }
        public int InsertHotelMeal(SMSA_HotelMeal_ST HotelMeal)
        {
            try
            {
                db.SMSA_HotelMeal_ST.Add(HotelMeal);
                db.SaveChanges();
                return HotelMeal.HMealId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void HotelHotelMeal(SMSA_HotelMeal_ST HotelMeal)
        {
            try
            {
                db.Entry(HotelMeal).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteHotelMeal(SMSA_HotelMeal_ST HotelMeal, int Code, int id)
        {
            try
            {
                decimal? HotelCode_ = 0;
                decimal? MealCode_ = 0;
                var respMeal = db.SMSA_HotelMeal_ST.Where(x => x.HMealId == Code && x.HotelId == id).FirstOrDefault();
                if (respMeal != null)
                {
                    MealCode_ = respMeal.HMealId;
                    HotelCode_ = respMeal.HotelId;
                    db.SMSA_HotelMeal_ST.Remove(respMeal);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
