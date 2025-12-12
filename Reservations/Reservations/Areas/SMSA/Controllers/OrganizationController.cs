using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Reservations.Areas.SMSA
{
    public class OrganizationController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/Organization
        public ActionResult OrganizationIndex()
        {
            try
            {
                string url = "smsa/organization/GetAllOrganization";
                var organization = uclient.GetEntityList<SMSA_Organization_ST>(url);
                return View(organization);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Organization Api/SMSA/Organization/OrganizationIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpGet]
        public ActionResult Organization(decimal? Code)
        {
            ViewBag.OrgType = new SelectList(new List<Object>
            {
                  new {value = "G", text = "Group of company"},new {value = "S", text = "Single"},
                  new {value = "T", text = "Temporary"},new {value = "O", text = "Others"}
            }, "value", "text");

            if (Code > 0)
            {
                string url = "smsa/Organization/GetOrganizationById/";
                SMSA_Organization_ST organization = uclient.GetEntityById<SMSA_Organization_ST>(url, Code.Value);
                ViewBag.OrgType = new SelectList(new List<Object>
                {
                    new {value = "G", text = "Group of company"},new {value = "S", text = "Single"},
                    new {value = "T", text = "Temporary"},new {value = "O", text = "Others"}
                }, "value", "text",organization.OrgType);
                organization.Status = ((organization.Status == null) || (organization.Status == "Y")) ? "Y" : "N";
                return View(organization);
            }
            return View();
        }
        [Decrypted]
        [HttpPost]
        public ActionResult Organization(int? user, int OrgId, int CompanyId,SMSA_Organization_ST organization)
        {
            bool result = false; string strMessage = "";

            organization.Status = ((organization.Status == null) || (organization.Status == "Y")) ? "Y" : "N";

            try
            {
                
                if (organization.OrgID > 0)// Edit
                {
                    string url = "smsa/Organization/UpdateOrganization/";
                    organization.CreatedOn = DateTime.Now;
                    organization.CreatedBy = user; //Convert.ToInt32(Session["UserID"].ToString());
                    uclient.InsertEntity(url + organization.OrgID, organization);
                    result = true; strMessage = "Organization successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {
                    string url = "smsa/Organization/InsertOrganization/";
                    organization.CreatedOn = DateTime.Now;
                    organization.CreatedBy = user; //Convert.ToInt32(Session["UserID"].ToString());
                    uclient.InsertEntity(url, organization);
                    result = true; strMessage = "Organization successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Organization Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteOrganization(decimal Code)
        {
            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("smsa/Organization/DeleteOrganization/?Code=" + Code);
                result = true; strMessage = "Organization successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "Organization Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
    }
}