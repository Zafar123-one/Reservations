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
    public class HotelCategoryController : ApiController
    {
        RVSEntities db = new RVSEntities();
        #region HotelCategory (SMSA_HotelCategory_ST)
        public List<HotelCategory> GetAllHotelCategory()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_HotelCategory_ST.Select(x => new HotelCategory()
            {
                HCategoryId= x.HCategoryId,
                Description = x.Description,
                Active = x.Active,
                CompanyId = x.CompanyId,
               

            }).ToList();
            resp.Select(x => x.Company = db.SMSA_CompanyMst_ST.Where(s => s.CompanyID == x.CompanyId).Select(o => o.CompanyName).FirstOrDefault()).ToList();
            return resp;
        }
        public SMSA_HotelCategory_ST GetHotelCategoryById(int id)
        {
            var resp = db.SMSA_HotelCategory_ST.Where(x => x.HCategoryId == id).FirstOrDefault();
            return resp;
        }
        public int InsertHotelCategory(SMSA_HotelCategory_ST HotelCategory)
        {
            try
            {
                db.SMSA_HotelCategory_ST.Add(HotelCategory);
                db.SaveChanges();
                return HotelCategory.HCategoryId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateHotelCategory(SMSA_HotelCategory_ST HotelCategory)
        {
            try
            {
                db.Entry(HotelCategory).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteHotelCategory(SMSA_HotelCategory_ST HotelCategory, int Code)
        {
            try
            {
                var resq = db.SMSA_HotelCategory_ST.Where(x => x.HCategoryId == Code).FirstOrDefault();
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
