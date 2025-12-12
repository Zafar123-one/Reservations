using RMS_Service.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using RMS_Service.Controllers;

namespace RMS_Service.Areas.SRCC.Controllers
{
    public class SalesAccountController : BaseController
    {
        #region Sales Account (SRCC_SalesAccount_ST)
        public List<SalesAccount> GetAllSalesAccount()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SRCC_SalesAccount_ST.Select(x => new SalesAccount()
            {
                SaleAccId = x.SaleAccId,
                OrgId = x.OrgId,
                CompanyId = x.CompanyId,
                SaleAccount = x.SaleAccount,
                AccountType = x.AccountType == "A" ? "Agent" : x.AccountType == "S" ? "Sub Agent" : "None",
                ParentSaleId = x.ParentSaleId,
                Address = x.Address,
                Area = x.Area,
                Phone = x.Phone,
                Mobile = x.Mobile,
                CreditLimit = x.CreditLimit,
                IBAN = x.IBAN,
                AccountNo = x.AccountNo,
                SwiftCode = x.SwiftCode,
                BankId = x.BankId,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn

            }).ToList();
            resp.Select(x => x.Bank = db.SMSA_Bank_ST.Where(s => s.BankId == x.BankId).Select(s => s.BankName).FirstOrDefault()).ToList();
            resp.Select(x => x.ParentSale = db.SRCC_SalesAccount_ST.Where(s => s.SaleAccId == x.ParentSaleId).Select(s => s.SaleAccount).FirstOrDefault()).ToList();
            resp.Select(x => x.Organization = db.SMSA_Organization_ST.Where(s => s.OrgID == x.OrgId).Select(s => s.Title).FirstOrDefault()).ToList();
            resp.Select(x => x.CompanyName = db.SMSA_CompanyMst_ST.Where(s => s.CompanyID == x.CompanyId).Select(s => s.CompanyName).FirstOrDefault()).ToList();
            return resp;
        }
        public SRCC_SalesAccount_ST GetSalesAccountById(int id)
        {
            var resp = db.SRCC_SalesAccount_ST.Where(x => x.SaleAccId == id).FirstOrDefault();
            return resp;
        }
        public List<SRCC_SalesAccount_ST> GetAllSalesAccountById(int? id)
        {
            db.Configuration.ProxyCreationEnabled = false;

            if (id > 0)
            {
                var resp = db.SRCC_SalesAccount_ST.Where(x => x.SaleAccId == id).ToList();
                return resp;
            }
            else
            {
                var resp = db.SRCC_SalesAccount_ST.ToList();
                return resp;
            }
        }
        public int InsertSalesAccount(SRCC_SalesAccount_ST salesAccount)
        {
            try
            {
                int maxIntCode = 0;
                if (db.SRCC_SalesAccount_ST.Count() > 0)
                {
                    int temp;
                    var reqCodeList = db.SRCC_SalesAccount_ST.Select(x => (x.SaleAccId)).ToList();
                    maxIntCode = reqCodeList.Select(n => int.TryParse(n.ToString(), out temp) ? temp : 0).Max();
                }
                maxIntCode = maxIntCode + 1;
                salesAccount.SaleAccId = maxIntCode;
                db.SRCC_SalesAccount_ST.Add(salesAccount);
                db.SaveChanges();
                return salesAccount.SaleAccId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateSalesAccount(SRCC_SalesAccount_ST salesAccount)
        {
            try
            {
                db.Entry(salesAccount).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteSalesAccount(SRCC_SalesAccount_ST salesAccount, int Code)
        {
            try
            {
                var resq = db.SRCC_SalesAccount_ST.Where(x => x.SaleAccId == Code).FirstOrDefault();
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
        public int GetMaxSalesActCode()
        {
            int resp = Convert.ToInt32(db.SRCC_SalesAccount_ST.Select(x => x.SaleAccId).DefaultIfEmpty(0).Max());
            return resp;
        }
        #endregion
    }
}
