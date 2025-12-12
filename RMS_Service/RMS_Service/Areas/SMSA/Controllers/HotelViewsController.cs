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
    public class HotelViewsController : ApiController
    {
        RVSEntities db = new RVSEntities();
        #region HotelViews (SMSA_HotelViews_ST)
        public List<HotelViews> GetAllHotelViews()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_HotelViews_ST.Select(x => new HotelViews()
            {
                HViewId = x.HViewId,
                Title = x.Title,
                Description = x.Description,
                CompanyId = x.CompanyId               
            }).ToList();
            resp.Select(x => x.Company = db.SMSA_CompanyMst_ST.Where(s => s.CompanyID == x.CompanyId).Select(o => o.CompanyName).FirstOrDefault()).ToList();
            return resp;
        }
        public SMSA_HotelViews_ST GetHotelViewsById(int id)
        {
            var resp = db.SMSA_HotelViews_ST.Where(x => x.HViewId == id).FirstOrDefault();
            return resp;
        }
        public int InsertHotelViews(SMSA_HotelViews_ST HotelViews)
        {
            try
            {
                db.SMSA_HotelViews_ST.Add(HotelViews);
                db.SaveChanges();
                return HotelViews.HViewId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateHotelViews(SMSA_HotelViews_ST HotelViews)
        {
            try
            {
                db.Entry(HotelViews).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteHotelViews(SMSA_HotelViews_ST HotelViews, int Code)
        {
            try
            {
                var resq = db.SMSA_HotelViews_ST.Where(x => x.HViewId == Code).FirstOrDefault();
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
