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
    public class ReportsInvoiceController : ApiController
    {
        RVSEntities db = new RVSEntities();

        public List<Rpt_Invoice_Reservation_Result> GetInvoiceRecords(string invno, decimal? resno)
        {
            try
            {
                var result = db.Rpt_Invoice_Reservation(invno, resno).ToList();
                return result;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
