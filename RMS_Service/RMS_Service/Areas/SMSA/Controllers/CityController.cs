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
    public class CityController : BaseController
    {
        #region City (Smsa_City_St)
        public List<City> GetAllCity()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_City_ST.Select(x => new City()
            {
                CityID = x.CityID,
                Title = x.Title,
                CityName = x.CityName,
                CountryID = x.CountryID,
                CreateBy = x.CreateBy,
                CreateOn = x.CreateOn

            }).ToList();
            resp.Select(x => x.Country = db.SMSA_Country_ST.Where(s => s.CountryID == x.CountryID).Select(s => s.CountryName).FirstOrDefault()).ToList();
            return resp;
        }
        public SMSA_City_ST GetCityById(int id)
        {
            var resp = db.SMSA_City_ST.Where(x => x.CityID == id).FirstOrDefault();
            return resp;
        }
        public List<City> GetCityListById(int id)
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_City_ST.Select(x => new City()
            {
                CityID = x.CityID,
                Title = x.Title,
                CityName = x.CityName,
                CountryID = x.CountryID,
                CreateBy = x.CreateBy,
                CreateOn = x.CreateOn

            }).Where(x => x.CountryID == id).ToList();
            resp.Select(x => x.Country = db.SMSA_Country_ST.Where(s => s.CountryID == x.CountryID).Select(s => s.CountryName).FirstOrDefault()).ToList();
            return resp;
        }
        public int InsertCity(SMSA_City_ST City)
        {
            try
            {
                db.SMSA_City_ST.Add(City);
                db.SaveChanges();
                return City.CityID;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateCity(SMSA_City_ST City)
        {
            try
            {
                db.Entry(City).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteCity(SMSA_City_ST City, int Code)
        {
            try
            {
                var resq = db.SMSA_City_ST.Where(x => x.CityID == Code).FirstOrDefault();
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
