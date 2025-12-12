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
    public class CompanyController : ApiController
    {
        RVSEntities db = new RVSEntities();
        #region Company (Smsa_Companymst_St)
        public List<Company> GetAllCompany()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_CompanyMst_ST.Select(x => new Company()
            {
                OrgID = x.OrgID,
                CompanyID = x.CompanyID,
                CompanyName = x.CompanyName,
                logoPath = x.logoPath,
                EstID = x.EstID,
                TotalEmp = x.TotalEmp,
                Activity = x.Activity,
                Salutation = x.Salutation,
                ContactPerson = x.ContactPerson,
                UserName = x.UserName,
                Address = x.Address,
                Area = x.Area,
                CityID = x.CityID,
                Phone = x.Phone,
                Mobile = x.Mobile,
                Email = x.Email,
                VerifyEmail = x.VerifyEmail,
                SaleAccId = x.SaleAccId,
                IsActive = x.IsActive,
                IsApproved = x.IsApproved,
                Terms = x.Terms,
                Balance = x.Balance,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn,
                ModifyOn = x.ModifyOn,
                ModifyBy = x.ModifyBy

            }).ToList();
            resp.Select(x => x.Organization = db.SMSA_Organization_ST.Where(s => s.OrgID == x.OrgID).Select(s => s.Title).FirstOrDefault()).ToList();
            return resp;
        }
        public SMSA_CompanyMst_ST GetCompanyById(int id)
        {
            var resp = db.SMSA_CompanyMst_ST.Where(x => x.CompanyID == id).FirstOrDefault();
            return resp;
        }
        public List<Company> GetCompanyListById(int id)
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_CompanyMst_ST.Select(x => new Company()
            {
                OrgID = x.OrgID,
                CompanyID = x.CompanyID,
                CompanyName = x.CompanyName,
                logoPath = x.logoPath,
                EstID = x.EstID,
                TotalEmp = x.TotalEmp,
                Activity = x.Activity,
                Salutation = x.Salutation,
                ContactPerson = x.ContactPerson,
                UserName = x.UserName,
                Address = x.Address,
                Area = x.Area,
                CityID = x.CityID,
                Phone = x.Phone,
                Mobile = x.Mobile,
                Email = x.Email,
                VerifyEmail = x.VerifyEmail,
                SaleAccId = x.SaleAccId,
                IsActive = x.IsActive,
                IsApproved = x.IsApproved,
                Terms = x.Terms,
                Balance = x.Balance,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn,
                ModifyOn = x.ModifyOn,
                ModifyBy = x.ModifyBy

            }).Where(x => x.OrgID == id).ToList();
            resp.Select(x => x.Organization = db.SMSA_Organization_ST.Where(s => s.OrgID == x.OrgID).Select(s => s.Title).FirstOrDefault()).ToList();
            return resp;
        }
        public int InsertCompany(SMSA_CompanyMst_ST Company)
        {
            try
            {
                db.SMSA_CompanyMst_ST.Add(Company);
                db.SaveChanges();
                return Company.CompanyID;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateCompany(SMSA_CompanyMst_ST Company)
        {
            try
            {
                db.Entry(Company).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteCompany(SMSA_CompanyMst_ST Company, int Code)
        {
            try
            {
                var resq = db.SMSA_CompanyMst_ST.Where(x => x.CompanyID == Code).FirstOrDefault();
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
        public int GetMaxCompanyMstCode()
        {
            int resp = Convert.ToInt32(db.SMSA_CompanyMst_ST.Select(x => x.CompanyID).DefaultIfEmpty(0).Max());
            return resp;
        }
        #endregion
    }
}
