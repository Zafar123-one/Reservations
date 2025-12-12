using RMS_Service.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
namespace RMS_Service.Areas.SMSA.Controllers
{
    public class RolesController : ApiController
    {
        RVSEntities db = new RVSEntities();
        #region Roles (SMSA_Roles_ST)
        public List<Roles> GetAllRoles()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_Roles_ST.Select(x => new Roles()
            {
                RoleId = x.RoleId,
                 RoleName = x.RoleName,
                FormName = x.FormName,
                Header = x.Header,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn

            }).ToList();
            return resp;
        }
        public SMSA_Roles_ST GetRolesById(Guid id)
        {
            var resp = db.SMSA_Roles_ST.Where(x => x.RoleId == id).FirstOrDefault();
            return resp;
        }
        public Guid InsertRoles(SMSA_Roles_ST Roles)
        {
            try
            {
                db.SMSA_Roles_ST.Add(Roles);
                db.SaveChanges();
                return Roles.RoleId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateRoles(SMSA_Roles_ST Roles)
        {
            try
            {
                db.Entry(Roles).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteRoles(SMSA_Roles_ST Roles, Guid Code)
        {
            try
            {
                var resq = db.SMSA_Roles_ST.Where(x => x.RoleId == Code).FirstOrDefault();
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
