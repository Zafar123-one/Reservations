using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Reservations.Areas.SRCC.Controllers
{
    public class SalesAccountController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/HotelViews
        public ActionResult SalesAccountIndex()
        {
            try
            {
                string url = "SRCC/SalesAccount/GetAllSalesAccount";
                List<SRCC_SalesAccount_ST> SalesAccount = uclient.GetEntityList<SRCC_SalesAccount_ST>(url);
                return View(SalesAccount);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Hotel Views Setup Api/SRCC/SalesAccount/SalesAccountIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpGet]
        public ActionResult SalesAccount(decimal Code)
        {

            string url = "smsa/organization/GetAllOrganization";
            List<SMSA_Organization_ST> organization = uclient.GetEntityList<SMSA_Organization_ST>(url);
            ViewBag.OrgID = new SelectList(organization, "OrgID", "Title"); //Description

            url = "smsa/Company/GetAllCompany";
            List<SMSA_CompanyMst_ST> company = uclient.GetEntityList<SMSA_CompanyMst_ST>(url);
            ViewBag.CompanyId = new SelectList(company, "CompanyId", "CompanyName");

            url = "smsa/Bank/GetAllBank";
            List<SMSA_Bank_ST> Bank = uclient.GetEntityList<SMSA_Bank_ST>(url);
            ViewBag.BankId = new SelectList(Bank, "BankId", "BankName");

            ViewBag.AccountType = new SelectList(new List<Object>
            {
                new {value = "A", text = "Agent"},new {value = "S", text = "Sub Agent"}             
            }, "value", "text");

            url = "srcc/SalesAccount/GetAllSalesAccount";
            List<SRCC_SalesAccount_ST> ParentSaleAccount = uclient.GetEntityList<SRCC_SalesAccount_ST>(url);
            ViewBag.ParentSaleId = new SelectList(ParentSaleAccount, "SaleAccId", "SaleAccount");

            if (Code > 0)
            {
                url = "srcc/SalesAccount/GetSalesAccountById/";
                SRCC_SalesAccount_ST SalesAccount = uclient.GetEntityById<SRCC_SalesAccount_ST>(url, Code);

                ViewBag.OrgID = new SelectList(organization, "OrgID", "Title", SalesAccount.OrgId); //Description
                ViewBag.CompanyId = new SelectList(company, "CompanyId", "CompanyName", SalesAccount.CompanyId);
                ViewBag.BankId = new SelectList(Bank, "BankId", "BankName", SalesAccount.BankId);
                ViewBag.AccountType = new SelectList(new List<Object>
                {
                    new {value = "A",text = "Agent"},new {value = "S",text = "Sub Agent"}
                }, "value", "text",SalesAccount.AccountType);

                ViewBag.ParentSaleId = new SelectList(ParentSaleAccount, "SaleAccId", "SaleAccount", SalesAccount.ParentSaleId);
                return View(SalesAccount);
            }
            return View();
        }
        [HttpPost]
        public ActionResult SalesAccount(SRCC_SalesAccount_ST SalesAccount)
        {
            bool result = false; string strMessage = "";

            if (SalesAccount.AccountType == null)
            {
                SalesAccount.AccountType = ((SalesAccount.AccountType == null) || (SalesAccount.AccountType == "A")) ? "A" : "S";
            }

            try
            {
                if (SalesAccount.SaleAccId > 0)// Edit
                {
                    string url = "SRCC/SalesAccount/UpdateSalesAccount/" + SalesAccount.SaleAccId;
                    SalesAccount.CreatedOn = DateTime.Now;
                    SalesAccount.CreatedBy = Convert.ToInt32(Session["uid"].ToString()); //UserInfo
                    uclient.InsertEntity(url, SalesAccount);

                    url = "fngl/SubAccounts/GetSubAccountsByParentActId/";
                    FNGL_SubAccounts_ST accountMst = uclient.GetEntityById<FNGL_SubAccounts_ST>(url, SalesAccount.SaleAccId);
                    accountMst.SubActName = SalesAccount.SaleAccount;
                    accountMst.ModifyOn = DateTime.Now;
                    accountMst.ModifyBy = Convert.ToInt32(Session["uid"].ToString());
                    uclient.InsertEntity(url, accountMst);

                    result = true; strMessage = "Sales Account successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {                    
                    string url = "SRCC/SalesAccount/InsertSalesAccount";
                                        
                    SalesAccount.CreatedOn = DateTime.Now;
                    SalesAccount.CreatedBy = Convert.ToInt32(Session["uid"].ToString()); //UserInfo
                    int maxAccount = uclient.InsertEntity(url, SalesAccount);

                    url = "fngl/SubAccounts/InsertSubAccounts";

                    FNGL_SubAccounts_ST accountMst = new FNGL_SubAccounts_ST();
                    accountMst.ParentActId = maxAccount;
                    accountMst.SubActName = SalesAccount.SaleAccount;
                    accountMst.SubActType = "Commission Payable";
                    accountMst.IsActive = "Y";
                    accountMst.CreatedBy = Convert.ToInt32(Session["uid"].ToString());
                    accountMst.CreatedOn = DateTime.Now;
                    uclient.InsertEntity(url, accountMst);

                    result = true; strMessage = "SalesAccount successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "SalesAccount Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteSalesAccount(decimal Code)
        {
            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("Srcc/SalesAccount/DeleteSalesAccount/?Code=" + Code);
                result = true; strMessage = "SalesAccount successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "SalesAccount Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        public JsonResult GetddlCompanyMst(decimal Code)
        {
            bool result = false; string strMessage = "";
            try
            {
                string url = "smsa/Company/GetCompanyListById/";
                List<SMSA_CompanyMst_ST> companyMst = uclient.GetEntityListById<SMSA_CompanyMst_ST>(url, Code);
                return Json(new { data = companyMst, success = true, response = strMessage }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "CompanyMst Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
    }
}
