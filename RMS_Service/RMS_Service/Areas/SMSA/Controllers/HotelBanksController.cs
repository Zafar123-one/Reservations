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
    public class HotelBanksController : ApiController
    {
        RVSEntities db = new RVSEntities();
        #region HotelBanks (SMSA_HotelBanks_ST)
        public List<HotelBanks> GetAllHotelBanks()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_HotelBanks_ST.Select(x => new HotelBanks()
            {
                HBankId = x.HBankId,
                BankId = x.BankId,
                IBAN = x.IBAN,
                HotelId = x.HotelId,
                AccountNo = x.AccountNo,
                Active = x.Active,
                IsBilling = x.IsBilling,
                SwiftCode = x.SwiftCode

            }).ToList();
            return resp;
        }
        public SMSA_HotelBanks_ST GetHotelBanksById(int id)
        {
            var resp = db.SMSA_HotelBanks_ST.Where(x => x.HBankId == id).FirstOrDefault();
            return resp;
        }
        public List<SMSA_HotelBanks_ST> GetHotelBanksByHotelId(int id)
        {
            var resp = db.SMSA_HotelBanks_ST.Where(x => x.HotelId == id).ToList();
            return resp;
        }
        public int InsertHotelBanks(SMSA_HotelBanks_ST HotelBanks)
        {
            try
            {
                db.SMSA_HotelBanks_ST.Add(HotelBanks);
                db.SaveChanges();
                return HotelBanks.HBankId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateHotelBanks(SMSA_HotelBanks_ST HotelBanks)
        {
            try
            {
                db.Entry(HotelBanks).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteHotelBanks(SMSA_HotelBanks_ST HotelBanks, int Code,int id)
        {
            try
            {
                decimal? HotelCode_ = 0;
                decimal? BanksCode_ = 0;
                var respBanks = db.SMSA_HotelBanks_ST.Where(x => x.HBankId == Code && x.HotelId == id).FirstOrDefault();
                if (respBanks != null)
                {
                    BanksCode_ = respBanks.HBankId;
                    HotelCode_ = respBanks.HotelId;
                    db.SMSA_HotelBanks_ST.Remove(respBanks);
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
