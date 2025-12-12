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
    public class RoomTypeController : ApiController
    {
        RVSEntities db = new RVSEntities();
        #region RoomType (SMSA_RoomType_ST)
        public List<RoomType> GetAllRoomType()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_RoomType_ST.Select(x => new RoomType()
            {
                RoomTypeId = x.RoomTypeId,
                Title = x.Title,
                Description = x.Description,
                Active = x.Active,
                MaxPerson = x.MaxPerson

            }).ToList();
            return resp;
        }
        public SMSA_RoomType_ST GetRoomTypeById(int id)
        {
            var resp = db.SMSA_RoomType_ST.Where(x => x.RoomTypeId == id).FirstOrDefault();
            return resp;
        }
        public int InsertRoomType(SMSA_RoomType_ST RoomType)
        {
            try
            {
                db.SMSA_RoomType_ST.Add(RoomType);
                db.SaveChanges();
                return RoomType.RoomTypeId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateRoomType(SMSA_RoomType_ST RoomType)
        {
            try
            {
                db.Entry(RoomType).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteRoomType(SMSA_RoomType_ST RoomType, int Code)
        {
            try
            {
                var resq = db.SMSA_RoomType_ST.Where(x => x.RoomTypeId == Code).FirstOrDefault();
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
