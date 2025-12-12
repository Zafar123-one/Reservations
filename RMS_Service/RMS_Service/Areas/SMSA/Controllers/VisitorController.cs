using RMS_Service.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using RMS_Service.Controllers;

namespace RMS_Service.Areas.SMSA.Controllers
{
    public class VisitorController : BaseController
    {
        #region Visitor (SMSA_Visitor_ST)
        public List<Visitor> GetAllVisitor()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_Visitor_ST.Select(x => new Visitor()
            {
                VisitorId = x.VisitorId,
                VisitorTypeId = x.VisitorTypeId,
                VisitorName = x.VisitorName,
                Contact = x.Contact,
                PurposeofVisit = x.PurposeofVisit,
                VehicleTypeId = x.VehicleTypeId,
                VehicleNo = x.VehicleNo,
                VisitStartDate = x.VisitStartDate,
                VisitEndDate = x.VisitEndDate,
                IsAdult = x.IsAdult,
                NationalCardNo = x.NationalCardNo,
                CreatedOn = x.CreatedOn,
                CreatedBy = x.CreatedBy

            }).ToList();
            resp.Select(x => x.VisitorTypeName = db.SMSA_VisitorType_ST.Where(s => s.VisitorTypeId == x.VisitorTypeId).Select(s => s.VisitorTypeName).FirstOrDefault()).ToList();
            resp.Select(x => x.VehicleTypeName = db.SMSA_VehicleType_ST.Where(s => s.VehicleTypeId == x.VehicleTypeId).Select(s => s.VehicleTypeName).FirstOrDefault()).ToList();
            return resp;
        }
        public SMSA_Visitor_ST GetVisitorById(int id)
        {
            var resp = db.SMSA_Visitor_ST.Where(x => x.VisitorId == id).FirstOrDefault();
            return resp;
        }
        public List<Visitor> GetVisitorListById(int id)
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_Visitor_ST.Select(x => new Visitor()
            {
                VisitorId = x.VisitorId,
                VisitorTypeId = x.VisitorTypeId,
                VisitorName = x.VisitorName,
                Contact = x.Contact,
                PurposeofVisit = x.PurposeofVisit,
                VehicleTypeId = x.VehicleTypeId,
                VehicleNo = x.VehicleNo,
                VisitStartDate = x.VisitStartDate,
                VisitEndDate = x.VisitEndDate,
                IsAdult = x.IsAdult,
                NationalCardNo = x.NationalCardNo,
                CreatedOn = x.CreatedOn,
                CreatedBy = x.CreatedBy

            }).Where(x => x.VisitorId == id).ToList();            
            return resp;
        }
        public int InsertVisitor(SMSA_Visitor_ST Visitor)
        {
            try
            {
                db.SMSA_Visitor_ST.Add(Visitor);
                db.SaveChanges();
                return Visitor.VisitorId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateVisitor(SMSA_Visitor_ST Visitor)
        {
            try
            {
                db.Entry(Visitor).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteVisitor(SMSA_Visitor_ST Visitor, int Code)
        {
            try
            {
                var resq = db.SMSA_Visitor_ST.Where(x => x.VisitorId == Code).FirstOrDefault();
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
