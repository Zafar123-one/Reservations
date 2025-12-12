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
    public class UserTypeController : BaseController
    {
        #region User Type (SMIM_UserType_ST)
        public List<UserType> GetAllUserType()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMIM_UserType_ST.Select(x => new UserType()
            {
                UserTypeId = x.UserTypeId,
                Type = x.Type,
                Description = x.Description

            }).ToList();
            return resp;
        }
        public SMIM_UserType_ST GetUserTypeById(int id)
        {
            var resp = db.SMIM_UserType_ST.Where(x => x.UserTypeId == id).FirstOrDefault();
            return resp;
        }
        public int InsertUserType(SMIM_UserType_ST userType)
        {
            try
            {
                db.SMIM_UserType_ST.Add(userType);
                db.SaveChanges();
                return userType.UserTypeId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateUserType(SMIM_UserType_ST userType)
        {
            try
            {
                db.Entry(userType).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteUserType(SMIM_UserType_ST userType, int Code)
        {
            try
            {
                var resq = db.SMIM_UserType_ST.Where(x => x.UserTypeId == Code).FirstOrDefault();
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
