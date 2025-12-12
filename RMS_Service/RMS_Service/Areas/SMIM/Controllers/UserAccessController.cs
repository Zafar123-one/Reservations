using RMS_Service.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using RMS_Service.Controllers;

namespace RMS_Service.Areas.SMIM.Controllers
{
    public class UserAccessController : BaseController
    {
        
        #region User Access (SMIM_UserAccess_ST)
        public List<UserAccess> GetAllUserAccess()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMIM_UserAccess_ST.Select(x => new UserAccess()
            {
                CoAccId = x.CoAccId,
                UserId = x.UserId,
                UserTypeId = x.UserTypeId,
                Allow = x.Allow

            }).ToList();
            return resp;
        }
        public SMIM_UserAccess_ST GetUserAccessById(int id)
        {
            var resp = db.SMIM_UserAccess_ST.Where(x => x.CoAccId == id).FirstOrDefault();
            return resp;
        }
        public int InsertUserAccess(SMIM_UserAccess_ST userAccess)
        {
            try
            {
                db.SMIM_UserAccess_ST.Add(userAccess);
                db.SaveChanges();
                return userAccess.CoAccId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateUserAccess(SMIM_UserAccess_ST userAccess)
        {
            try
            {
                db.Entry(userAccess).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteUserAccess(SMIM_UserAccess_ST userAccess, int Code)
        {
            try
            {
                var resq = db.SMIM_UserAccess_ST.Where(x => x.CoAccId == Code).FirstOrDefault();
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
