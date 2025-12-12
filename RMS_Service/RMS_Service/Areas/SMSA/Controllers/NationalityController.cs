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
    public class NationalityController : ApiController
    {
        RVSEntities db = new RVSEntities();
        #region Nationality (SMSA_Nationality_ST)
        public List<Nationalitys> GetAllNationality()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_Nationality_ST.Select(x => new Nationalitys()
            {
                NationalityId = x.NationalityId,
                Nationality = x.Nationality,

            }).ToList();
            return resp;
        }
        public SMSA_Nationality_ST GetNationalityById(int id)
        {
            var resp = db.SMSA_Nationality_ST.Where(x => x.NationalityId == id).FirstOrDefault();
            return resp;
        }
        public int InsertNationality(SMSA_Nationality_ST Nationality)
        {
            try
            {
                db.SMSA_Nationality_ST.Add(Nationality);
                db.SaveChanges();
                return Nationality.NationalityId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateNationality(SMSA_Nationality_ST Nationality)
        {
            try
            {
                db.Entry(Nationality).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteNationality(SMSA_Nationality_ST Nationality, int Code)
        {
            try
            {
                var resq = db.SMSA_Nationality_ST.Where(x => x.NationalityId == Code).FirstOrDefault();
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
