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
    public class HotelAllotmentMstController : ApiController
    {
        RVSEntities db = new RVSEntities();
        #region Hotel Allotment Master (SMSA_HotelAllotmentMst_TR)
        public List<AllotmentMst> GetAllAllotmentMst()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_HotelAllotmentMst_TR.Select(x => new AllotmentMst()
            {
                AllotmentId = x.AllotmentId,
                HotelId = x.HotelId,
                SaleAccId = x.SaleAccId,
                AllotedRooms = x.AllotedRooms,
                Active = x.Active,
                EffFrom = x.EffFrom,
                EffTo = x.EffTo,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn

            }).ToList();
            resp.Select(x => x.Hotel = db.SMSA_HotelMst_ST.Where(s => s.HotelId == x.HotelId).Select(s => s.HotelName).FirstOrDefault()).ToList();
            resp.Select(x => x.SaleAccount = db.SRCC_SalesAccount_ST.Where(s => s.SaleAccId == x.SaleAccId).Select(s => s.SaleAccount).FirstOrDefault()).ToList();
            return resp;
        }
        public IQueryable<AllotementHotel> GetAllotmentHotel()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = from s in db.SMSA_HotelAllotmentMst_TR
                       join a in db.SMSA_HotelMst_ST on s.HotelId equals a.HotelId
                       select new AllotementHotel()
                       {
                           AllotmentId = s.AllotmentId,
                           HotelId = a.HotelId,
                           HotelName = a.HotelName
                       };
            return resp;

        }
        public AllotmentMst GetAllotmentMstById(int id)
        {
            try
            {

                AllotmentMst allotmentMst = new AllotmentMst();
                allotmentMst.AllotmentDtl = new List<AllotmentDtl>();
                if (id > 0)
                {
                    #region Hotel Allotment Master (SMSA_HotelAllotmentMst_TR)
                    db.Configuration.ProxyCreationEnabled = false;
                    var respHotelAllotmentMst = db.SMSA_HotelAllotmentMst_TR.Where(x => x.AllotmentId == id).FirstOrDefault();
                    respHotelAllotmentMst.SMSA_HotelAllotmentDtl_TR = db.SMSA_HotelAllotmentDtl_TR.Where(s => s.AllotementId == respHotelAllotmentMst.AllotmentId).ToList();

                    allotmentMst.AllotmentId = respHotelAllotmentMst.AllotmentId;
                    allotmentMst.HotelId = respHotelAllotmentMst.HotelId;
                    allotmentMst.SaleAccId = respHotelAllotmentMst.SaleAccId;
                    allotmentMst.AllotedRooms = respHotelAllotmentMst.AllotedRooms;
                    allotmentMst.Active = respHotelAllotmentMst.Active;
                    allotmentMst.EffFrom = respHotelAllotmentMst.EffFrom;
                    allotmentMst.EffTo = respHotelAllotmentMst.EffTo;
                    allotmentMst.CreatedBy = respHotelAllotmentMst.CreatedBy;
                    allotmentMst.CreatedOn = respHotelAllotmentMst.CreatedOn;
                    #endregion

                    #region Hotel Allotment Detail (SMSA_HotelAllotmentDtl_TR)
                    foreach (var item in respHotelAllotmentMst.SMSA_HotelAllotmentDtl_TR)
                    {
                        allotmentMst.AllotmentDtl.Add(new AllotmentDtl
                        {
                            AllotmentDtlId = item.AllotmentDtlId,
                            AllotementId = item.AllotementId,
                            Title = item.Title,
                            RoomTypeId = item.RoomTypeId,
                            TotalRooms = item.TotalRooms,
                            ConsumedRooms = item.ConsumedRooms,
                            HViewId = item.HViewId,
                            MealTypeId = item.MealTypeId,
                            MealAmount = item.MealAmount,
                            TotalNights = item.TotalNights,
                            RatePerNight = item.RatePerNight,
                            TotalAmount = item.TotalAmount,
                            NetTotal = item.NetTotal,
                            EffFrom = item.EffFrom,
                            EffTo = item.EffTo,
                            CreatedBy = item.CreatedBy,
                            CreatedOn = item.CreatedOn

                        });
                    }
                    #endregion

                    return allotmentMst;
                }

                return allotmentMst;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int InsertAllotmentMstDtl(AllotmentMst AllotmentMaster)
        {
            try
            {
                bool result = false; string strMessage = "";
                SMSA_HotelAllotmentMst_TR allotmentMst = new SMSA_HotelAllotmentMst_TR();
                if (AllotmentMaster.AllotmentId > 0)// Edit
                {
                    #region Update Hotel Allotment Master (SMSA_HotelAllotmentMst_TR)
                    allotmentMst.AllotmentId = AllotmentMaster.AllotmentId;
                    allotmentMst.HotelId = AllotmentMaster.HotelId;
                    allotmentMst.SaleAccId = AllotmentMaster.SaleAccId;
                    allotmentMst.AllotedRooms = AllotmentMaster.AllotedRooms;
                    allotmentMst.Active = AllotmentMaster.Active;
                    allotmentMst.EffFrom = AllotmentMaster.EffFrom;
                    allotmentMst.EffTo = AllotmentMaster.EffTo;
                    allotmentMst.CreatedBy = AllotmentMaster.CreatedBy;
                    allotmentMst.CreatedOn = AllotmentMaster.CreatedOn;
                    db.Entry(allotmentMst).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                    result = true; strMessage = "Hotel Allotement Master successfully updated.";
                    #endregion

                    #region Add/Update Hotel Allotment Detail (SMSA_HotelAllotmentDtl_TR) 
                    foreach (AllotmentDtl item in AllotmentMaster.AllotmentDtl)
                    {
                        SMSA_HotelAllotmentDtl_TR hotelAllotementDtl = new SMSA_HotelAllotmentDtl_TR();

                        if (item.AllotmentDtlId > 0)
                        {
                            hotelAllotementDtl.AllotementId = allotmentMst.AllotmentId;
                            hotelAllotementDtl.AllotmentDtlId = item.AllotmentDtlId;
                            hotelAllotementDtl.Title = item.Title;
                            hotelAllotementDtl.RoomTypeId = item.RoomTypeId;
                            hotelAllotementDtl.TotalRooms = item.TotalRooms;
                            hotelAllotementDtl.ConsumedRooms = item.ConsumedRooms;
                            hotelAllotementDtl.HViewId = item.HViewId;
                            hotelAllotementDtl.MealTypeId = item.MealTypeId;
                            hotelAllotementDtl.MealAmount = item.MealAmount;
                            hotelAllotementDtl.TotalNights = item.TotalNights;
                            hotelAllotementDtl.RatePerNight = item.RatePerNight;
                            hotelAllotementDtl.TotalAmount = item.TotalAmount;
                            hotelAllotementDtl.NetTotal = item.NetTotal;
                            hotelAllotementDtl.EffFrom = item.EffFrom;
                            hotelAllotementDtl.EffTo = item.EffTo;
                            hotelAllotementDtl.CreatedBy = AllotmentMaster.CreatedBy; //item.CreatedBy
                            hotelAllotementDtl.CreatedOn = AllotmentMaster.CreatedOn; //item.CreatedOn
                            db.Entry(hotelAllotementDtl).State = System.Data.Entity.EntityState.Modified;
                            db.SaveChanges();
                            result = true; strMessage = "Hotel Allotement Detail successfully updated.";
                        }
                        else
                        {
                            if (item.TotalAmount != null && item.NetTotal != null)
                            {
                                hotelAllotementDtl.AllotementId = AllotmentMaster.AllotmentId;
                                //hotelAllotementDtl.AllotmentDtlId = item.AllotmentDtlId;
                                hotelAllotementDtl.Title = item.Title;
                                hotelAllotementDtl.RoomTypeId = item.RoomTypeId;
                                hotelAllotementDtl.TotalRooms = item.TotalRooms;
                                hotelAllotementDtl.ConsumedRooms = item.ConsumedRooms;
                                hotelAllotementDtl.HViewId = item.HViewId;
                                hotelAllotementDtl.MealTypeId = item.MealTypeId;
                                hotelAllotementDtl.MealAmount = item.MealAmount;
                                hotelAllotementDtl.TotalNights = item.TotalNights;
                                hotelAllotementDtl.RatePerNight = item.RatePerNight;
                                hotelAllotementDtl.TotalAmount = item.TotalAmount;
                                hotelAllotementDtl.NetTotal = item.NetTotal;
                                hotelAllotementDtl.EffFrom = item.EffFrom;
                                hotelAllotementDtl.EffTo = item.EffTo;
                                hotelAllotementDtl.CreatedBy = AllotmentMaster.CreatedBy; //item.CreatedBy
                                hotelAllotementDtl.CreatedOn = AllotmentMaster.CreatedOn; //item.CreatedOn
                                db.SMSA_HotelAllotmentDtl_TR.Add(hotelAllotementDtl);
                                db.SaveChanges();
                                result = true; strMessage = "Hotel Allotement Detail successfully saved.";
                            }
                        }

                    }
                    #endregion

                }

                else
                {
                    if (AllotmentMaster.HotelId != null && AllotmentMaster.SaleAccId != null )
                    {
                        #region Add Hotel Allotement Master (SMSA_HotelAllotmentMst_TR)
                        //allotmentMst.AllotmentId = AllotmentMaster.AllotmentId;
                        allotmentMst.HotelId = AllotmentMaster.HotelId;
                        allotmentMst.SaleAccId = AllotmentMaster.SaleAccId;
                        allotmentMst.AllotedRooms = AllotmentMaster.AllotedRooms;
                        allotmentMst.Active = AllotmentMaster.Active;
                        allotmentMst.EffFrom = AllotmentMaster.EffFrom;
                        allotmentMst.EffTo = AllotmentMaster.EffTo;
                        allotmentMst.CreatedBy = AllotmentMaster.CreatedBy;
                        allotmentMst.CreatedOn = AllotmentMaster.CreatedOn;
                        db.SMSA_HotelAllotmentMst_TR.Add(allotmentMst);
                        db.SaveChanges();
                        result = true; strMessage = "Hotel Allotement Master successfully saved.";
                        #endregion
                    }

                    #region Add Hotel Allotement Detail (SMSA_HotelAllotmentDtl_TR)
                    foreach (AllotmentDtl item in AllotmentMaster.AllotmentDtl)
                    {
                        SMSA_HotelAllotmentDtl_TR hotelAllotementDtl = new SMSA_HotelAllotmentDtl_TR();

                        if (item.TotalAmount != null && item.NetTotal != null)
                        {
                            hotelAllotementDtl.AllotementId = allotmentMst.AllotmentId;
                            //hotelAllotementDtl.AllotmentDtlId = item.AllotmentDtlId;
                            hotelAllotementDtl.Title = item.Title;
                            hotelAllotementDtl.RoomTypeId = item.RoomTypeId;
                            hotelAllotementDtl.TotalRooms = item.TotalRooms;
                            hotelAllotementDtl.ConsumedRooms = item.ConsumedRooms;
                            hotelAllotementDtl.HViewId = item.HViewId;
                            hotelAllotementDtl.MealTypeId = item.MealTypeId;
                            hotelAllotementDtl.MealAmount = item.MealAmount;
                            hotelAllotementDtl.TotalNights = item.TotalNights;
                            hotelAllotementDtl.RatePerNight = item.RatePerNight;
                            hotelAllotementDtl.TotalAmount = item.TotalAmount;
                            hotelAllotementDtl.NetTotal = item.NetTotal;
                            hotelAllotementDtl.EffFrom = item.EffFrom;
                            hotelAllotementDtl.EffTo = item.EffTo;
                            hotelAllotementDtl.CreatedBy = AllotmentMaster.CreatedBy; //item.CreatedBy
                            hotelAllotementDtl.CreatedOn = AllotmentMaster.CreatedOn; //item.CreatedOn
                            db.SMSA_HotelAllotmentDtl_TR.Add(hotelAllotementDtl);
                            db.SaveChanges();
                            result = true; strMessage = "Hotel Allotement Detail successfully saved.";
                        }

                    }
                    #endregion

                    result = true; strMessage = "Hotel Allotement Master/Detail successfully saved.";
                }
                return Convert.ToInt32(AllotmentMaster.AllotmentId);
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void DeleteAllotmentMstDtl(SMSA_HotelAllotmentMst_TR AllotmentMaster, int Code)
        {
            try
            {
                bool result = false; string strMessage = "";
                var resp = db.SMSA_HotelAllotmentDtl_TR.Where(x => x.AllotementId == Code).ToList();
                if (resp.Count() > 0)
                {
                    result = true; strMessage = "Child record is already exist!";
                    return;
                }
                else
                {
                    var respAllotementDtl = db.SMSA_HotelAllotmentDtl_TR.Where(x => x.AllotementId == Code).ToList();
                    if (respAllotementDtl != null)
                        db.SMSA_HotelAllotmentDtl_TR.RemoveRange(respAllotementDtl);

                    var resqHotelAllotementMst = db.SMSA_HotelAllotmentMst_TR.Where(x => x.AllotmentId == Code).FirstOrDefault();
                    db.SMSA_HotelAllotmentMst_TR.Remove(resqHotelAllotementMst);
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
