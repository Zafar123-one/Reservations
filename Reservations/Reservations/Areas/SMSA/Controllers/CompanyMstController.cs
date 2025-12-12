using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Reservations.Areas.SMSA.Controllers
{
    public class CompanyMstController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/CompanyMst
        public ActionResult CompanyMstIndex()
        {
            try
            {
                string url = "smsa/Company/GetAllCompany";
                List<SMSA_CompanyMst_ST> companyMst = uclient.GetEntityList<SMSA_CompanyMst_ST>(url);
                return View(companyMst);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "companyMst Setup Api/SMSA/Company/CompanyMstIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
         
        }
        [HttpGet]
        public ActionResult CompanyMst(decimal Code)
        {            
            string url = "smsa/organization/GetAllOrganization";
            List<SMSA_Organization_ST> organization = uclient.GetEntityList<SMSA_Organization_ST>(url);

            ViewBag.OrgID = new SelectList(organization, "OrgID", "Title"); //Description
            ViewBag.UserID = Convert.ToInt32(Session["uid"].ToString());

            if (Code > 0)
            {
                url = "smsa/Company/GetCompanyById/";
                SMSA_CompanyMst_ST companyMst = uclient.GetEntityById<SMSA_CompanyMst_ST>(url, Code);
   
                ViewBag.OrgID = new SelectList(organization, "OrgID", "Title", companyMst.OrgID); //Description
                return View(companyMst);
            }
            return View();
        }
        [HttpPost]
        public ActionResult CompanyMst(SMSA_CompanyMst_ST companyMst) //int? user, int? OrgId, int? CompanyId
        {
            bool result = false; string strMessage = "";
            try
            {
                if (companyMst.CompanyID > 0)// Edit
                {
                    string url = "smsa/Company/UpdateCompany/" + companyMst.CompanyID;
                    companyMst.ModifyOn = DateTime.Now;
                    companyMst.ModifyBy = Convert.ToInt32(Session["uid"].ToString());
                    uclient.InsertEntity(url, companyMst);

                    url = "fngl/SubAccounts/GetSubAccountsByParentActId/";
                    FNGL_SubAccounts_ST accountMst = uclient.GetEntityById<FNGL_SubAccounts_ST>(url, companyMst.CompanyID);
                    accountMst.SubActName = companyMst.CompanyName;
                    accountMst.ModifyOn = DateTime.Now;
                    accountMst.ModifyBy = Convert.ToInt32(Session["uid"].ToString());
                    uclient.InsertEntity(url, accountMst);

                    result = true; strMessage = "Company Account successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {                    
                    string url = "smsa/Company/InsertCompany";
                    
                    companyMst.CreatedOn = DateTime.Now;
                    companyMst.CreatedBy = Convert.ToInt32(Session["uid"].ToString());
                    int maxAccount = uclient.InsertEntity(url, companyMst);

                    url = "fngl/SubAccounts/InsertSubAccounts";

                    FNGL_SubAccounts_ST accountMst = new FNGL_SubAccounts_ST();
                    accountMst.ParentActId = maxAccount;
                    accountMst.SubActName = companyMst.CompanyName;
                    accountMst.SubActType = "Capital";
                    accountMst.IsActive = "Y";
                    accountMst.CreatedBy = Convert.ToInt32(Session["uid"].ToString());
                    accountMst.CreatedOn = DateTime.Now;
                    uclient.InsertEntity(url, accountMst);

                    result = true; strMessage = "Company successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Company Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }

          
        }
        [HttpPost]
        public ActionResult DeleteCompanyMst(decimal Code)
        {    
            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("smsa/Company/DeleteCompany/?Code=" + Code);
                result = true; strMessage = "Company successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "Company Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
    }
}