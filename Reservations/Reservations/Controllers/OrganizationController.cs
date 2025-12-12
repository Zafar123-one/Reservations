using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Reservations.Models;
using Reservations.UserServiceClass;

namespace Reservations.Controllers
{
    public class OrganizationController : Controller
    {
        UserServiceModel db = new UserServiceModel();
        UsersClient uclient = new UsersClient();
        Utility utility = new Utility();
        // GET: Organization

        public ActionResult NewRegistration()
        {
            string url = "smsa/organization/GetAllOrganization";
            var tempOtgList = uclient.GetEntityList<SMSA_Organization_ST>(url);
            return View(tempOtgList);
        }

        [HttpPost]
        [Decrypted]
        public ActionResult IsApproved(int OrgId, string status, int? user, int? OrgCode, int? CompanyCode)
        {
            try
            {
                string desc = status == "A" ? "Approved" : "Disapproved";
                string url = "smsa/organization/getorganizationbyid?id=";
                var tempOrg = uclient.GetEntityById<SMSA_Organization_ST>(url, OrgCode.Value); //db.HRMS_Organization_ST.Where(x => x.OrgID == OrgId).FirstOrDefault();
                if (tempOrg.Status == "A")
                {
                    return Json(new { success = false, response = "Organization already approved." });
                }

                tempOrg.Status = status;

                url = "smsa/organization/updateorganization?id=";
                uclient.InsertEntity(url, tempOrg);
                

                if (tempOrg.OrgType == "S")
                {
                    #region Create Company if Type is Single
                    var users =  db.GetAllUsers();
                    var tt = users.Where(x => x.OrgId == OrgCode.Value && x.UserTypeId == 3).FirstOrDefault();
                    int maxIntCode = 0;
                    SMSA_CompanyMst_ST tempCompany = new SMSA_CompanyMst_ST();
                    tempCompany.CompanyName = tempOrg.Description == null ? tempOrg.Title : tempOrg.Description;
                    tempCompany.ContactPerson = tt.FirstName + ' ' + tt.LastName;
                    tempCompany.CreatedBy = user;
                    tempCompany.CreatedOn = DateTime.Now;
                    tempCompany.Email = tt.Email;
                    //tempCompany.HRPkgId = tempOrg.HRPkgId.Value;
                    tempCompany.IsActive = "Y";
                    tempCompany.IsApproved = "Y";
                    tempCompany.OrgID = OrgCode.Value;
                    tempCompany.Salutation = "1";
                    tempCompany.Terms = "N";
                    tempCompany.UserName = tempOrg.UserName.Substring(3);
                    tempCompany.VerifyEmail = tt.Email;
                    //tempCompany.ZipCode = tt.ZipCode;
                    //tempCompany.SrvProviderId = db.SRCC_ServiceProvider_ST.Select(x => x.SrvProviderId).First();
                    //tempCompany.CountryID = db.SMSA_Country_ST.Where(x => x.Title.Trim() == "AE").Select(x => x.CountryID).FirstOrDefault();
                    //tempCompany.CityID = db.SMSA_City_ST.Where(x => x.Title.Trim() == "DXB").Select(x => x.CityID).FirstOrDefault();
                    url = "smsa/company/insertcity";
                    tempCompany.CompanyID = uclient.InsertEntity(url, tempCompany);
                    //db.HRMS_CompanyMst_ST.Add(tempCompany);
                    //db.SaveChanges();
                    #endregion

                    #region Create User for Single Company
                    SMIM_UserMst_ST companyUser = new SMIM_UserMst_ST();
                    companyUser.UserName = tempOrg.UserName.Substring(3);
                    companyUser.CompanyId = tempCompany.CompanyID;
                    companyUser.Email = tt.Email;
                    companyUser.FirstName = tt.FirstName;
                    companyUser.LastName = tt.LastName;
                    companyUser.Mobile = tt.Mobile;
                    companyUser.OrgId = OrgCode.Value;
                    //companyUser.ParentUserId = tt.UserId;
                    companyUser.Phone = tt.Phone;
                    companyUser.Salutation = 1;
                    companyUser.UserTypeId = db.getUserTypes().Where(x => x.Type == "C").Select(x => x.UserTypeId).FirstOrDefault();
                    companyUser.CreateOn = System.DateTime.Now;
                    companyUser.CreatedBy = 1;
                    db.InsertUser(companyUser);

                    #endregion
                }
                if (status == "A")
                {
                    var tempUser = db.GetUserByUserName(tempOrg.UserName);// db.HRMS_UserMst_ST.Where(x => x.UserName == tempOrg.UserName).FirstOrDefault();
                    if (tempOrg.OrgType == "S")
                        tempUser = db.GetUserByUserName(tempOrg.UserName.Substring(3));//db.HRMS_UserMst_ST.Where(x => x.UserName == tempOrg.UserName.Substring(3)).FirstOrDefault();

                   // assignRole(tempOrg.HRPkgId.Value, tempUser.UserName);

                    // Generate a new 12-character password with 1 non-alphanumeric character.
                    string password = utility.GetUniqueKey(8);//Membership.GeneratePassword(8, 0);
                    MembershipCreateStatus userstatus;
                    MembershipUser newUser = Membership.CreateUser(tempUser.UserName, password, tempUser.UserName, "ok", "ok", true, out userstatus);

                    string body = string.Empty;
                    using (StreamReader reader = new StreamReader(Server.MapPath("~/emailer/SignupAppEmail.html")))
                    {
                        body = reader.ReadToEnd();

                    }

                    body = body.Replace("{Username}", tempOrg.UserName.Substring(3));
                    body = body.Replace("{Password}", password);

                    utility.sendMail(tempUser.Email, "Login Credentials", body);
                }
                return Json(new { success = true, response = "Organization " + desc + "." });
            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Approval Organization", ex);
                return Json(new { success = false, response = ex.Message.ToString() });
            }
        }
    }
}