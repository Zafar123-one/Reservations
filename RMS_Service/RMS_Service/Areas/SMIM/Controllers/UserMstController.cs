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
    public class UserMstController : BaseController
    {
     
        #region User Master (SMIM_UserMst_ST)
        public List<UserMst> GetAllUserMst()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMIM_UserMst_ST.Select(x => new UserMst()
            {
                UserId = x.UserId,
                UserTypeId = x.UserTypeId,
                OrgId = x.OrgId,
                CompanyId = x.CompanyId,
                UserName = x.UserName,
                Salutation = x.Salutation,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Email = x.Email,
                Phone = x.Phone,
                Mobile = x.Mobile,
                ZipCode = x.ZipCode,
                LoginDate = x.LoginDate,
                CreateOn = x.CreateOn,
                CreatedBy = x.CreatedBy,
                SACId = x.SACId

            }).ToList();
            return resp;
        }
        public SMIM_UserMst_ST GetUserMstById(int id)
        {
            var resp = db.SMIM_UserMst_ST.Where(x => x.UserId == id).FirstOrDefault();
            return resp;
        }
        public int InsertUserMst(SMIM_UserMst_ST userMst)
        {
            try
            {
                db.SMIM_UserMst_ST.Add(userMst);
                db.SaveChanges();
                return userMst.UserId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateUserMst(SMIM_UserMst_ST userMst)
        {
            try
            {
                db.Entry(userMst).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteUserMst(SMIM_UserMst_ST userMst, int Code)
        {
            try
            {
                var resq = db.SMIM_UserMst_ST.Where(x => x.UserId == Code).FirstOrDefault();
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
