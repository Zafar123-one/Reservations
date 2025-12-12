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
    public class MealTypeController : ApiController
    {
        RVSEntities db = new RVSEntities();
        #region MealType (SMSA_MealType_ST)
        public List<MealType> GetAllMealType()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_MealType_ST.Select(x => new MealType()
            {
                MealTypeId = x.MealTypeId,
                OrgID = x.OrgId,
                CompanyID = x.CompanyId,
                HotelId = x.HotelId,
                Title = x.Title,
                Description = x.Description,
                Active = x.Active,
                Rate = x.Rate

            }).ToList();
            resp.Select(x => x.Organization = db.SMSA_Organization_ST.Where(s => s.OrgID == x.OrgID).Select(s => s.Title).FirstOrDefault()).ToList();
            resp.Select(x => x.CompanyName = db.SMSA_CompanyMst_ST.Where(s => s.CompanyID == x.CompanyID).Select(s => s.CompanyName).FirstOrDefault()).ToList();
            resp.Select(x => x.HotelName = db.SMSA_HotelMst_ST.Where(s => s.HotelId == x.HotelId).Select(s => s.HotelName).FirstOrDefault()).ToList();
            return resp;
        }
        public SMSA_MealType_ST GetMealTypeById(int id)
        {
            var resp = db.SMSA_MealType_ST.Where(x => x.MealTypeId == id).FirstOrDefault();
            return resp;
        }
        public int InsertMealType(SMSA_MealType_ST MealType)
        {
            try
            {
                db.SMSA_MealType_ST.Add(MealType);
                db.SaveChanges();
                return MealType.MealTypeId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateMealType(SMSA_MealType_ST MealType)
        {
            try
            {
                db.Entry(MealType).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteMealType(SMSA_MealType_ST MealType, int Code)
        {
            try
            {
                var resq = db.SMSA_MealType_ST.Where(x => x.MealTypeId == Code).FirstOrDefault();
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
