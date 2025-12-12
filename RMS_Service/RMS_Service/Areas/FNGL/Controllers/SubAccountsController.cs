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
    public class SubAccountsController : BaseController
    {
        #region SubAccounts (FNGL_SubAccounts_ST)
        public List<SubAccounts> GetAllSubAccounts()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.FNGL_SubAccounts_ST.Select(x => new SubAccounts()
            {
                SubAccountId = x.SubAccountId,
                ParentActId = x.ParentActId,
                SubActName = x.SubActName,
                SubActType = x.SubActType,
                IsActive = x.IsActive,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn,
                ModifyBy = x.ModifyBy,
                ModifyOn = x.ModifyOn,

            }).ToList();            
            return resp;
        }
        public FNGL_SubAccounts_ST GetSubAccountsById(int id)
        {
            var resp = db.FNGL_SubAccounts_ST.Where(x => x.SubAccountId == id).FirstOrDefault();
            return resp;
        }
        public FNGL_SubAccounts_ST GetSubAccountsByParentActId(int id)
        {
            var resp = db.FNGL_SubAccounts_ST.Where(x => x.ParentActId == id).FirstOrDefault();
            return resp;
        }
        public int InsertSubAccounts(FNGL_SubAccounts_ST SubAccounts)
        {
            try
            {
                db.FNGL_SubAccounts_ST.Add(SubAccounts);
                db.SaveChanges();
                return SubAccounts.SubAccountId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateSubAccounts(FNGL_SubAccounts_ST SubAccounts)
        {
            try
            {
                db.Entry(SubAccounts).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteSubAccounts(FNGL_SubAccounts_ST SubAccounts, int Code)
        {
            try
            {
                var resq = db.FNGL_SubAccounts_ST.Where(x => x.SubAccountId == Code).FirstOrDefault();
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
