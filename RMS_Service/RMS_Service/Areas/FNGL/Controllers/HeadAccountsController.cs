using RMS_Service.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using RMS_Service.Controllers;

namespace RMS_Service.Areas.FNGL.Controllers
{
    public class HeadAccountsController : BaseController
    {
        #region HeadAccounts (FNGL_HeadAccounts_ST)
        public List<HeadAccounts> GetAllHeadAccounts()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.FNGL_HeadAccounts_ST.Select(x => new HeadAccounts()
            {
                ChartOfAccountID = x.ChartOfAccountID,
                AccountCode = x.AccountCode,
                GroupAct = x.GroupAct,
                AccountName = x.AccountName,
                AccountType = x.AccountType,
                ActLevelDigit = x.ActLevelDigit,
                AccountNature = x.AccountNature,                
                RelatedAccount = x.RelatedAccount,
                RelatedTaxAccount = x.RelatedTaxAccount,
                PartyBookAccount = x.PartyBookAccount,
                Address1 = x.Address1,
                Address2 = x.Address2,
                Phone = x.Phone,
                Fax = x.Fax,
                Email = x.Email,
                ContactPerson = x.ContactPerson,
                MobileNo = x.MobileNo,
                GstNo = x.GstNo,
                NtnNo = x.NtnNo,
                CreditDays = x.CreditDays,
                CreditLimit = x.CreditLimit,
                January = x.January,
                Febuary = x.Febuary,
                March = x.March,
                April = x.April,
                May = x.May,
                June = x.June,
                July = x.July,
                August = x.August,
                September = x.September,
                October = x.October,
                November = x.November,
                December = x.December,
                Remarks = x.Remarks,
                Cancel = x.Cancel,
                ClosingBalance = x.ClosingBalance,
                TaxType = x.TaxType,
                LcValue = x.LcValue,
                Currency = x.Currency,
                CloseLC = x.CloseLC,
                LCType = x.LCType,
                MaturityDate = x.MaturityDate,
                SectorCode = x.SectorCode,
                Opening_Debit = x.Opening_Debit,
                Opening_Credit = x.Opening_Credit,
                Old_Code = x.Old_Code,
                Swift_Code = x.Swift_Code,
                Account_Title = x.Account_Title,
                Account_No = x.Account_No,
                Branch_Name = x.Branch_Name,
                Bank_Name = x.Bank_Name

            }).ToList(); 
            return resp;
        }
        public FNGL_HeadAccounts_ST GetHeadAccountsById(int id)
        {
            var resp = db.FNGL_HeadAccounts_ST.Where(x => x.ChartOfAccountID == id).FirstOrDefault();
            return resp;
        }
        public long GetMaxHeadAccountsId()
        {
            long resp = Convert.ToInt32(db.FNGL_HeadAccounts_ST.Select(x => x.ChartOfAccountID).DefaultIfEmpty(0).Max());
            return resp;
        }
        public long InsertHeadAccounts(FNGL_HeadAccounts_ST HeadAccounts)
        {
            try
            {
                db.FNGL_HeadAccounts_ST.Add(HeadAccounts);
                db.SaveChanges();
                return HeadAccounts.ChartOfAccountID;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateHeadAccounts(FNGL_HeadAccounts_ST HeadAccounts)
        {
            try
            {
                db.Entry(HeadAccounts).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteHeadAccounts(FNGL_HeadAccounts_ST HeadAccounts, int Code)
        {
            try
            {
                var resq = db.FNGL_HeadAccounts_ST.Where(x => x.ChartOfAccountID == Code).FirstOrDefault();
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
        public List<FNGL_HeadAccounts_FirstLevel_Result> GetIHeadAccountsFirstLevel(string actleveldigit)
        {
            try
            {
                var result = db.FNGL_HeadAccounts_FirstLevel(actleveldigit).ToList();
                return result;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        #endregion
    }
}
