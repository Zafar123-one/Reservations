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
    public class OrganizationController : ApiController
    {

        RVSEntities db = new RVSEntities();
        #region Organization (SMSA_Organization_ST)
        public List<Organization> GetAllOrganization()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_Organization_ST.Select(x => new Organization()
            {
                OrgID = x.OrgID,
                Title = x.Title,
                Description = x.Description,
                OrgType = x.OrgType == "S" ? "Single" : x.OrgType == "T" ? "Temporary" : x.OrgType == "G" ? "Group of company" : x.OrgType == "O" ? "Other" : "None",
                Reference = x.Reference,
                Reason = x.Reason,
                SaleAccId = x.SaleAccId,
                Status = x.Status == null || x.Status == "N" ? "Inactive" : "Active",
                UserName = x.UserName,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn

            }).ToList();
            return resp;
        }
        public SMSA_Organization_ST GetOrganizationById(int id)
        {
            var resp = db.SMSA_Organization_ST.Where(x => x.OrgID == id).FirstOrDefault();
            return resp;
        }
        public int InsertOrganization(SMSA_Organization_ST Organization)
        {
            try
            {
                db.SMSA_Organization_ST.Add(Organization);
                db.SaveChanges();
                return Organization.OrgID;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateOrganization(SMSA_Organization_ST Organization)
        {
            try
            {
                db.Entry(Organization).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteOrganization(SMSA_Organization_ST Organization, int Code)
        {
            try
            {
                var resq = db.SMSA_Organization_ST.Where(x => x.OrgID == Code).FirstOrDefault();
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
