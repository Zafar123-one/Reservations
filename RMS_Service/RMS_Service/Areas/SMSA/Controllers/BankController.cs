using RMS_Service.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using RMS_Service.Controllers;
using System.Text;

namespace RMS_Service.Areas.SMSA.Controllers
{
    public class BankController : BaseController
    {
        #region Bank (SMSA_Bank_ST)
        public List<Bank> GetAllBank()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_Bank_ST.Select(x => new Bank()
            {
                BankId = x.BankId,
                BankCode = x.BankCode,
                BankName = x.BankName,
                RoutingCode = x.RoutingCode,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn

            }).ToList();
            return resp;
        }
        public SMSA_Bank_ST GetBankById(int id)
        {
            var resp = db.SMSA_Bank_ST.Where(x => x.BankId == id).FirstOrDefault();
            return resp;
        }
        public int InsertBank(SMSA_Bank_ST Bank)
        {
            try
            {
                db.SMSA_Bank_ST.Add(Bank);
                db.SaveChanges();
                return Bank.BankId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateBank(SMSA_Bank_ST Bank)
        {
            try
            {
                db.Entry(Bank).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteBank(SMSA_Bank_ST Bank, int Code)
        {
            try
            {
                var resq = db.SMSA_Bank_ST.Where(x => x.BankId == Code).FirstOrDefault();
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
