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
    public class UserTypeAccessController : BaseController
    {

        #region User Type Access (SMIM_UserTypeAccess_ST)
        public List<UserTypeAccess> GetAllUserTypeAccess()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMIM_UserTypeAccess_ST.Select(x => new UserTypeAccess()
            {
                AccessId = x.AccessId,
                UserTypeId = x.UserTypeId,
                AccessType = x.AccessType,
                Description = x.Description,
                Allow = x.Allow,
                RoleId = x.RoleId

            }).ToList();
            return resp;
        }
        public SMIM_UserTypeAccess_ST GetUserTypeAccessById(int id)
        {
            var resp = db.SMIM_UserTypeAccess_ST.Where(x => x.AccessId == id).FirstOrDefault();
            return resp;
        }
        public int InsertUserTypeAccess(SMIM_UserTypeAccess_ST userTA)
        {
            try
            {
                db.SMIM_UserTypeAccess_ST.Add(userTA);
                db.SaveChanges();
                return userTA.AccessId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateUserTypeAccess(SMIM_UserTypeAccess_ST userTA)
        {
            try
            {
                db.Entry(userTA).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteUserTypeAccess(SMIM_UserTypeAccess_ST userTA, int Code)
        {
            try
            {
                var resq = db.SMIM_UserTypeAccess_ST.Where(x => x.AccessId == Code).FirstOrDefault();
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
