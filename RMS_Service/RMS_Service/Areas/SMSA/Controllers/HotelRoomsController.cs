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
    public class HotelRoomsController : ApiController
    {

        RVSEntities db = new RVSEntities();
        #region HotelRooms (SMSA_HotelRooms_ST)
        public List<HotelRooms> GetAllHotelRooms()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_HotelRooms_ST.Select(x => new HotelRooms()
            {
                HotelRoomId = x.HotelRoomId,
                HotelId = x.HotelId,
                RoomTypeId = x.RoomTypeId,
                TotalRooms = x.TotalRooms,
                Rate = x.Rate,
                Active = x.Active,
                EffFrom = x.EffFrom,
                EffTo = x.EffTo

            }).ToList();
            return resp;
        }
        public SMSA_HotelRooms_ST GetHotelRoomsById(int id)
        {
            var resp = db.SMSA_HotelRooms_ST.Where(x => x.HotelRoomId == id).FirstOrDefault();
            return resp;
        }
        public List<SMSA_HotelRooms_ST> GetHotelRoomsByHotelId(int id)
        {
            var resp = db.SMSA_HotelRooms_ST.Where(x => x.HotelId == id).ToList();
            return resp;
        }
        public int InsertHotelRooms(SMSA_HotelRooms_ST HotelRooms)
        {
            try
            {
                db.SMSA_HotelRooms_ST.Add(HotelRooms);
                db.SaveChanges();
                return HotelRooms.HotelRoomId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateHotelRooms(SMSA_HotelRooms_ST HotelRooms)
        {
            try
            {
                db.Entry(HotelRooms).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteHotelRooms(SMSA_HotelRooms_ST HotelRooms, int Code,int id)
        {
            try
            {
                decimal? HotelCode_ = 0;
                decimal? RoomsCode_ = 0;
                var respRooms = db.SMSA_HotelRooms_ST.Where(x => x.HotelRoomId == Code && x.HotelId == id).FirstOrDefault();
                if (respRooms != null)
                {
                    RoomsCode_ = respRooms.HotelRoomId;
                    HotelCode_ = respRooms.HotelId;
                    db.SMSA_HotelRooms_ST.Remove(respRooms);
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
