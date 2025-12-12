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
    public class ControlAccountsController : BaseController
    {
        #region ControlAccounts (FNGL_ControlAccounts_ST)
        public List<ControlAccounts> GetAllControlAccounts()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.FNGL_ControlAccounts_ST.Select(x => new ControlAccounts()
            {
                ControlAccountId = x.ControlAccountId,
                ChartOfAccountID = x.ChartOfAccountID,
                AccountName = x.AccountName,
                AccountCode = x.AccountCode,
                GroupAct = x.GroupAct,
                ActLevelDigit = x.ActLevelDigit,

            }).ToList();
            resp.Select(x => x.ChartofActName = db.FNGL_HeadAccounts_ST.Where(s => s.ChartOfAccountID == x.ChartOfAccountID).Select(s => s.AccountName).FirstOrDefault()).ToList();
            return resp;
        }
        public FNGL_ControlAccounts_ST GetControlAccountsById(int id)
        {
            var resp = db.FNGL_ControlAccounts_ST.Where(x => x.ControlAccountId == id).FirstOrDefault();
            return resp;
        }
        public int InsertControlAccounts(FNGL_ControlAccounts_ST ControlAccounts)
        {
            try
            {
                db.FNGL_ControlAccounts_ST.Add(ControlAccounts);
                db.SaveChanges();
                return ControlAccounts.ControlAccountId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateControlAccounts(FNGL_ControlAccounts_ST ControlAccounts)
        {
            try
            {
                db.Entry(ControlAccounts).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteControlAccounts(FNGL_ControlAccounts_ST ControlAccounts, int Code)
        {
            try
            {
                var resq = db.FNGL_ControlAccounts_ST.Where(x => x.ControlAccountId == Code).FirstOrDefault();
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
