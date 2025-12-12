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
    public class VehicleTypeController : BaseController
    {
        #region VehicleType (SMSA_VehicleType_ST)
        public List<VehicleType> GetAllVehicleType()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_VehicleType_ST.Select(x => new VehicleType()
            {
                VehicleTypeId = x.VehicleTypeId,
                VehicleTypeName = x.VehicleTypeName,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn

            }).ToList();            
            return resp;
        }
        public SMSA_VehicleType_ST GetVehicleTypeById(int id)
        {
            var resp = db.SMSA_VehicleType_ST.Where(x => x.VehicleTypeId == id).FirstOrDefault();
            return resp;
        }
        public List<VehicleType> GetVehicleTypeListById(int id)
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_VehicleType_ST.Select(x => new VehicleType()
            {
                VehicleTypeId = x.VehicleTypeId,
                VehicleTypeName = x.VehicleTypeName,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn

            }).Where(x => x.VehicleTypeId == id).ToList();            
            return resp;
        }
        public int InsertVehicleType(SMSA_VehicleType_ST VehicleType)
        {
            try
            {
                db.SMSA_VehicleType_ST.Add(VehicleType);
                db.SaveChanges();
                return VehicleType.VehicleTypeId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateVehicleType(SMSA_VehicleType_ST VehicleType)
        {
            try
            {
                db.Entry(VehicleType).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteVehicleType(SMSA_VehicleType_ST VehicleType, int Code)
        {
            try
            {
                var resq = db.SMSA_VehicleType_ST.Where(x => x.VehicleTypeId == Code).FirstOrDefault();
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
