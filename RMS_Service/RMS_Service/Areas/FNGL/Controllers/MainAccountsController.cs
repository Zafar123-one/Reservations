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
    public class MainAccountsController : BaseController
    {
        #region MainAccounts (FNGL_MainAccounts_ST)
        public List<MainAccounts> GetAllMainAccounts()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.FNGL_MainAccounts_ST.Select(x => new MainAccounts()
            {
                MainAccountId = x.MainAccountId,
                ControlAccountId = x.ControlAccountId,
                AccountCode = x.AccountCode,
                GroupAct = x.GroupAct,
                AccountName = x.AccountName,
                ActLevelDigit = x.ActLevelDigit

            }).ToList();
            resp.Select(x => x.ControlAccountName = db.FNGL_ControlAccounts_ST.Where(s => s.ControlAccountId == x.ControlAccountId).Select(s => s.AccountName).FirstOrDefault()).ToList();
            return resp;
        }
        public FNGL_MainAccounts_ST GetMainAccountsById(int id)
        {
            var resp = db.FNGL_MainAccounts_ST.Where(x => x.MainAccountId == id).FirstOrDefault();
            return resp;
        }
        public int InsertMainAccounts(FNGL_MainAccounts_ST MainAccounts)
        {
            try
            {
                db.FNGL_MainAccounts_ST.Add(MainAccounts);
                db.SaveChanges();
                return MainAccounts.MainAccountId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateMainAccounts(FNGL_MainAccounts_ST MainAccounts)
        {
            try
            {
                db.Entry(MainAccounts).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteMainAccounts(FNGL_MainAccounts_ST MainAccounts, int Code)
        {
            try
            {
                var resq = db.FNGL_MainAccounts_ST.Where(x => x.MainAccountId == Code).FirstOrDefault();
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
