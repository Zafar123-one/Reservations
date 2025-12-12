using RMS_Service.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using RMS_Service.Controllers;

namespace RMS_Service.Areas.FNGL.Controllers
{
    public class AccountsController : BaseController
    {
        #region Accounts (FNGL_Accounts_ST)
        public List<Accounts> GetAllAccounts()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.FNGL_Accounts_ST.Select(x => new Accounts()
            {
                AccountId = x.AccountId,
                MainAccountId = x.MainAccountId,
                SubAccountId = x.SubAccountId,
                EntryDate = x.EntryDate,
                AccountName = x.AccountName,
                Credit = x.Credit,
                Debit = x.Debit,
                Balance = x.Balance                

            }).OrderBy(x => x.AccountId).ToList();
            resp.Select(x => x.MainAccountName = db.FNGL_MainAccounts_ST.Where(s => s.MainAccountId == x.MainAccountId).Select(s => s.AccountName).FirstOrDefault()).ToList();
            resp.Select(x => x.SubAccountName = db.FNGL_SubAccounts_ST.Where(s => s.SubAccountId == x.SubAccountId).Select(s => s.SubActName).FirstOrDefault()).ToList();
            return resp;
        }
        public FNGL_Accounts_ST GetAccountsById(int id)
        {
            var resp = db.FNGL_Accounts_ST.Where(x => x.AccountId == id).FirstOrDefault();
            return resp;
        }
        public int GetMaxAccountsId()
        {
            int resp = Convert.ToInt32(db.FNGL_Accounts_ST.Select(x => x.AccountId).DefaultIfEmpty(0).Max());
            return resp;
        }
        public decimal GetRunningBalance()
        {
            decimal resp = Convert.ToDecimal(db.FNGL_Accounts_ST.OrderByDescending(x => x.EntryDate).ThenByDescending(x => x.AccountId).Select(x => x.Balance ?? 0.00m).FirstOrDefault());
            return resp;
        }
        public int InsertAccounts(FNGL_Accounts_ST Accounts)
        {
            try
            {
                db.FNGL_Accounts_ST.Add(Accounts);
                db.SaveChanges();
                return Accounts.AccountId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateAccounts(FNGL_Accounts_ST Accounts)
        {
            try
            {
                db.Entry(Accounts).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteAccounts(FNGL_Accounts_ST Accounts, int Code)
        {
            try
            {
                var resq = db.FNGL_Accounts_ST.Where(x => x.AccountId == Code).FirstOrDefault();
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
