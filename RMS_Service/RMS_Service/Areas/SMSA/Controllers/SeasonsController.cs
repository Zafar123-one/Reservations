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
    public class SeasonsController : BaseController
    {
        #region Seasons (SMSA_Seasons_ST)
        public List<Seasons> GetAllSeasons()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_Seasons_ST.Select(x => new Seasons()
            {
                SeasonId = x.SeasonId,
                SeasonName = x.SeasonName

            }).ToList();
            return resp;
        }
        public SMSA_Seasons_ST GetSeasonsById(int id)
        {
            var resp = db.SMSA_Seasons_ST.Where(x => x.SeasonId == id).FirstOrDefault();
            return resp;
        }
        public int InsertSeasons(SMSA_Seasons_ST Seasons)
        {
            try
            {
                db.SMSA_Seasons_ST.Add(Seasons);
                db.SaveChanges();
                return Seasons.SeasonId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateSeasons(SMSA_Seasons_ST Seasons)
        {
            try
            {
                db.Entry(Seasons).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteSeasons(SMSA_Seasons_ST Seasons, int Code)
        {
            try
            {
                var resq = db.SMSA_Seasons_ST.Where(x => x.SeasonId == Code).FirstOrDefault();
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
