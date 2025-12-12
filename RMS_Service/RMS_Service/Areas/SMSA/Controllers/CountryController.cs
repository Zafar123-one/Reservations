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
    public class CountryController : ApiController
    {
        RVSEntities db = new RVSEntities();
        #region Country (SMSA_Country_ST)
        public List<Country> GetAllCountry()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_Country_ST.Select(x => new Country()
            {
                CountryID = x.CountryID,
                Title = x.Title,
                CountryName = x.CountryName,
                CountryCode = x.CountryCode,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn

            }).ToList();
            return resp;
        }

        public List<SMSA_Country_ST> GetAllCountryById(int? id)
        {
            db.Configuration.ProxyCreationEnabled = false;

            if (id > 0)
            {
                var resp = db.SMSA_Country_ST.Where(x => x.CountryID == id).ToList();
                return resp;
            }
            else
            {
                var resp = db.SMSA_Country_ST.ToList();
                return resp;
            }
        }
        public SMSA_Country_ST GetCountryById(int id)
        {
            var resp = db.SMSA_Country_ST.Where(x => x.CountryID == id).FirstOrDefault();
            return resp;
        }
        public int InsertCountry(SMSA_Country_ST country)
        {
            try
            {               
                db.SMSA_Country_ST.Add(country);
                db.SaveChanges();
                return country.CountryID;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateCountry(SMSA_Country_ST country)
        {
            try
            {
                db.Entry(country).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteCountry(SMSA_Country_ST country, int Code)
        {
            try
            {
                var resq = db.SMSA_Country_ST.Where(x => x.CountryID == Code).FirstOrDefault();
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
