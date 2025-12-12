using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Reservations.Models;
using Microsoft.Reporting.WebForms;
using System.Data;
using System.Text;

namespace Reservations.Areas.SMSA.Controllers
{
    public class ReportController :Controller
    {
        UserServiceModel db = new UserServiceModel();
        UsersClient uclient = new UsersClient();
        Utility utility = new Utility();
        public ActionResult GetInvoiceRes(string invoNo,int resNo, string fileType)
        {
            string path = "";
            string datasetName = "";
            string paperOrientation = "P";

            DataTable dt = new DataTable(); 

            //var resp = dbWPS.GetUserActivityLog(FromDate, ToDate, UserId > 0 ? UserId.ToString() : "%");

            //string url = "smsa/ReportsInvoice/GetInvoiceRecords?invno=" + invoNo + "&resno=" + resNo;
            
            string url = "smsa/ReportsInvoice/GetInvoiceRecords?invno=" + invoNo + "&resno=" + resNo; 
            Console.WriteLine(url);
            var resp = uclient.GetEntityListByIds<Rpt_Invoice_Reservation_Result>(url);
            //dt = utility.LINQToDataTable(resp);
        

            if (resp!=null )
            {

                //ReportParameter[] parms = new ReportParameter[1];
                //parms[0] = new ReportParameter("Date", "From : " + Convert.ToDateTime(FromDate).ToString("dd-MMM-yyyy") + " till " + Convert.ToDateTime(ToDate).ToString("dd-MMM-yyyy"));
                //parms[1] = new ReportParameter("ToDate", Convert.ToDateTime(ToDate).ToString("dd-MMM-yyyy"));
                //parms[2] = new ReportParameter("User", "");

                //path = System.IO.Path.Combine(Server.MapPath("~/Reports/"), "Invoice.rdlc");
                path = System.IO.Path.Combine(Server.MapPath("~/Reports/"), "Beirut.rdlc");
                datasetName = "Reservation";

                return utility.GenerateReport(datasetName, path, resp, fileType, "0.25", "0.25", "0.25", "0.25", "A4", paperOrientation); //parms
            }
            return RedirectToAction("_NoDataFound", "Reports", new { q = Request.QueryString["q"].ToString() });
        }


    }
}
