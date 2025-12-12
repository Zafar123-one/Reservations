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
    public class VisitorTypeController : BaseController
    {
        #region VisitorType (SMSA_VisitorType_ST)
        public List<VisitorType> GetAllVisitorType()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_VisitorType_ST.Select(x => new VisitorType()
            {
                VisitorTypeId = x.VisitorTypeId,
                VisitorTypeName = x.VisitorTypeName,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn

            }).ToList();            
            return resp;
        }
        public SMSA_VisitorType_ST GetVisitorTypeById(int id)
        {
            var resp = db.SMSA_VisitorType_ST.Where(x => x.VisitorTypeId == id).FirstOrDefault();
            return resp;
        }
        public List<VisitorType> GetVisitorTypeListById(int id)
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_VisitorType_ST.Select(x => new VisitorType()
            {
                VisitorTypeId = x.VisitorTypeId,
                VisitorTypeName = x.VisitorTypeName,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn

            }).Where(x => x.VisitorTypeId == id).ToList();            
            return resp;
        }
        public int InsertVisitorType(SMSA_VisitorType_ST VisitorType)
        {
            try
            {
                db.SMSA_VisitorType_ST.Add(VisitorType);
                db.SaveChanges();
                return VisitorType.VisitorTypeId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateVisitorType(SMSA_VisitorType_ST VisitorType)
        {
            try
            {
                db.Entry(VisitorType).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteVisitorType(SMSA_VisitorType_ST VisitorType, int Code)
        {
            try
            {
                var resq = db.SMSA_VisitorType_ST.Where(x => x.VisitorTypeId == Code).FirstOrDefault();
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
