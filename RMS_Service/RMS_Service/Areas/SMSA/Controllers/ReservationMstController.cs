using RMS_Service.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Mvc;

namespace RMS_Service.Areas.SMSA.Controllers
{
    public class ReservationMstController : ApiController
    {
        RVSEntities db = new RVSEntities();
        #region Reservation Master (SMSA_ReservationMst_TR)
        public List<ReservationMst> GetAllReservationMst()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_ReservationMst_TR.Select(x => new ReservationMst()
            {
                ResId = x.ResId,
                ResDate = x.ResDate,
                ResType = x.ResType == "D" ? "Definite" : x.ResType == "T" ? "Tentative" : "None",
                TentativeOn = x.TentativeOn,
                TentativeBy = x.TentativeBy,
                RegistarNo = x.RegistarNo,
                ResBy = x.ResBy == "A" ? "Agent" : x.ResBy == "I" ? "Individual" : "None",
                SaleAccId = x.SaleAccId,
                FirstName = x.FirstName,
                MiddleName = x.MiddleName,
                LastName = x.LastName,
                RefNo = x.RefNo,
                NationalityId = x.NationalityId,
                ContactNo = x.ContactNo,
                Email = x.Email,
                PassportNo = x.PassportNo,
                ExpiryDate = x.ExpiryDate,
                ModifiedBy = x.ModifiedBy,
                ModifiedOn = x.ModifiedOn,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn

            }).ToList();
            resp.Select(x => x.SaleAccount = db.SRCC_SalesAccount_ST.Where(s => s.SaleAccId == x.SaleAccId).Select(s => s.SaleAccount).FirstOrDefault()).ToList();
            resp.Select(x => x.Nationality = db.SMSA_Country_ST.Where(s => s.CountryID == x.NationalityId).Select(s => s.CountryName).FirstOrDefault()).ToList();
            return resp;
        }
        public ReservationMst GetReservationMstById(int id)
        {
            try
            {

                ReservationMst reservationMst = new ReservationMst();
                reservationMst.ReservationDtl = new List<ReservationDtl>();
                if (id > 0)
                {
                    #region Reservation Master (SMSA_ReservationMst_TR)
                    db.Configuration.ProxyCreationEnabled = false;
                    var respReservationMst = db.SMSA_ReservationMst_TR.Where(x => x.ResId == id).FirstOrDefault();
                    respReservationMst.SMSA_ReservationDtl_TR = db.SMSA_ReservationDtl_TR.Where(s => s.ResId == respReservationMst.ResId).ToList();

                    reservationMst.ResId = respReservationMst.ResId;
                    reservationMst.ResDate = respReservationMst.ResDate;
                    reservationMst.ResType = respReservationMst.ResType;
                    reservationMst.TentativeOn = respReservationMst.TentativeOn;
                    reservationMst.TentativeBy = respReservationMst.TentativeBy;
                    reservationMst.RegistarNo = respReservationMst.RegistarNo;
                    reservationMst.ResBy = respReservationMst.ResBy;
                    reservationMst.SaleAccId = respReservationMst.SaleAccId;
                    reservationMst.FirstName = respReservationMst.FirstName;
                    reservationMst.MiddleName = respReservationMst.MiddleName;
                    reservationMst.LastName = respReservationMst.LastName;
                    reservationMst.RefNo = respReservationMst.RefNo;
                    reservationMst.NationalityId = respReservationMst.NationalityId;
                    reservationMst.ContactNo = respReservationMst.ContactNo;
                    reservationMst.Email = respReservationMst.Email;
                    reservationMst.PassportNo = respReservationMst.PassportNo;
                    reservationMst.ExpiryDate = respReservationMst.ExpiryDate;
                    reservationMst.CreatedBy = respReservationMst.CreatedBy;
                    reservationMst.CreatedOn = respReservationMst.CreatedOn;
                    reservationMst.ModifiedBy = respReservationMst.ModifiedBy;
                    reservationMst.ModifiedOn = respReservationMst.ModifiedOn;
                    #endregion

                    #region Reservation Detail (SMSA_ReservationDtl_TR)
                    foreach (var item in respReservationMst.SMSA_ReservationDtl_TR)
                    {
                        reservationMst.ReservationDtl.Add(new ReservationDtl
                        {
                            ResDtlId = item.ResDtlId,
                            ResId = item.ResId,
                            Source = item.Source,
                            AllotmentId = item.AllotmentId,
                            CityId = item.CityId,
                            HotelId = item.HotelId,
                            HViewId = item.HViewId,
                            RoomTypeId = item.RoomTypeId,
                            CheckIn = item.CheckIn,
                            CheckOut = item.CheckOut,
                            TotalNights = item.TotalNights,
                            Rooms = item.Rooms,
                            RatePerNight = item.RatePerNight,
                            Adult = item.Adult,
                            TotalAmount = item.TotalAmount,
                            MealTypeId = item.MealTypeId,
                            MealCount =item.MealCount,
                            TotalMeal = item.TotalMeal,
                            Discount = item.Discount,
                            Commission = item.Commission,
                            NetAmount = item.NetAmount,

                        });
                    }
                    #endregion

                    return reservationMst;
                }

                return reservationMst;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public int InsertReservationMstDtl(ReservationMst ReservationMaster)
        {
            try
            {
                bool result = false; string strMessage = "";
                SMSA_ReservationMst_TR reservationMst = new SMSA_ReservationMst_TR();
                if (ReservationMaster.ResId > 0)// Edit
                {
                    #region Update Reservation Master (SMSA_ReservationMst_TR)
                    reservationMst.ResId = ReservationMaster.ResId;
                    reservationMst.ResDate = ReservationMaster.ResDate;
                    reservationMst.ResType = ReservationMaster.ResType;
                    reservationMst.TentativeOn = ReservationMaster.TentativeOn;
                    reservationMst.TentativeBy = ReservationMaster.TentativeBy;
                    reservationMst.RegistarNo = ReservationMaster.RegistarNo;
                    reservationMst.ResBy = ReservationMaster.ResBy;
                    reservationMst.SaleAccId = ReservationMaster.SaleAccId;
                    reservationMst.FirstName = ReservationMaster.FirstName;
                    reservationMst.MiddleName = ReservationMaster.MiddleName;
                    reservationMst.LastName = ReservationMaster.LastName;
                    reservationMst.RefNo = ReservationMaster.RefNo;
                    reservationMst.NationalityId = ReservationMaster.NationalityId;
                    reservationMst.ContactNo = ReservationMaster.ContactNo;
                    reservationMst.Email = ReservationMaster.Email;
                    reservationMst.PassportNo = ReservationMaster.PassportNo;
                    reservationMst.ExpiryDate = ReservationMaster.ExpiryDate;
                    reservationMst.CreatedBy = ReservationMaster.CreatedBy;
                    reservationMst.CreatedOn = ReservationMaster.CreatedOn;
                    reservationMst.ModifiedBy = ReservationMaster.CreatedBy;
                    reservationMst.ModifiedOn = ReservationMaster.CreatedOn;
                    db.Entry(reservationMst).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                    result = true; strMessage = "Reservation master successfully updated.";
                    #endregion

                    #region Add/Update Reservation Detail (SMSA_ReservationDtl_TR) 
                    foreach (ReservationDtl item in ReservationMaster.ReservationDtl)
                    {
                        SMSA_ReservationDtl_TR reservationDtl = new SMSA_ReservationDtl_TR();

                        if (item.ResDtlId > 0)
                        {
                            reservationDtl.ResId = reservationMst.ResId;
                            reservationDtl.ResDtlId = item.ResDtlId;
                            reservationDtl.Source = item.Source;
                            reservationDtl.CityId = item.CityId;
                            reservationDtl.AllotmentId = item.AllotmentId;
                            if (item.AllotmentId != null && item.HotelId == null)
                            {
                                reservationDtl.HotelId = item.AllotmentId;  //reservationDtl.HotelId = item.HotelId;
                            }
                            else
                            {
                                reservationDtl.HotelId = item.HotelId;  //reservationDtl.HotelId = item.HotelId;
                            }
                            reservationDtl.HViewId = item.HViewId;
                            reservationDtl.RoomTypeId = item.RoomTypeId;
                            reservationDtl.CheckIn = item.CheckIn;
                            reservationDtl.CheckOut = item.CheckOut;
                            reservationDtl.TotalNights = item.TotalNights;
                            reservationDtl.Rooms = item.Rooms;
                            reservationDtl.RatePerNight = item.RatePerNight;
                            reservationDtl.Adult = item.Adult;
                            reservationDtl.TotalAmount = item.TotalAmount;
                            reservationDtl.MealTypeId = item.MealTypeId;
                            reservationDtl.MealCount = item.MealCount;
                            reservationDtl.TotalMeal = item.TotalMeal;
                            reservationDtl.Discount = item.Discount;
                            reservationDtl.Commission = item.Commission;
                            reservationDtl.NetAmount = item.NetAmount;                            
                            db.Entry(reservationDtl).State = System.Data.Entity.EntityState.Modified;
                            db.SaveChanges();
                            result = true; strMessage = "Reservation detail successfully updated.";
                        }
                        else
                        {
                            if (item.TotalAmount != null && item.NetAmount != null)
                            {
                                reservationDtl.ResId = ReservationMaster.ResId;
                                reservationDtl.Source = item.Source;
                                reservationDtl.CityId = item.CityId;
                                reservationDtl.AllotmentId = item.AllotmentId;
                                if (item.AllotmentId != null && item.HotelId == null)
                                {
                                    reservationDtl.HotelId = item.AllotmentId;  //HotelId
                                }
                                else
                                {
                                    reservationDtl.HotelId = item.HotelId;  //HotelId
                                }
                                reservationDtl.HViewId = item.HViewId;
                                reservationDtl.RoomTypeId = item.RoomTypeId;
                                reservationDtl.CheckIn = item.CheckIn;
                                reservationDtl.CheckOut = item.CheckOut;
                                reservationDtl.TotalNights = item.TotalNights;
                                reservationDtl.Rooms = item.Rooms;
                                reservationDtl.RatePerNight = item.RatePerNight;
                                reservationDtl.Adult = item.Adult;
                                reservationDtl.TotalAmount = item.TotalAmount;
                                reservationDtl.MealTypeId = item.MealTypeId;
                                reservationDtl.MealCount = item.MealCount;
                                reservationDtl.TotalMeal = item.TotalMeal;
                                reservationDtl.Discount = item.Discount;
                                reservationDtl.Commission = item.Commission;
                                reservationDtl.NetAmount = item.NetAmount;
                                db.SMSA_ReservationDtl_TR.Add(reservationDtl);
                                db.SaveChanges();
                                result = true; strMessage = "Reservation detail successfully saved.";
                            }
                        }

                    }
                    #endregion

                }

                else
                {
                    if (ReservationMaster.ResType != null && ReservationMaster.PassportNo != null)
                    {
                        #region Add Reservation Master (SMSA_ReservationMst_TR)
                        reservationMst.ResDate = ReservationMaster.ResDate;
                        reservationMst.ResType = ReservationMaster.ResType;
                        reservationMst.TentativeOn = ReservationMaster.TentativeOn;
                        reservationMst.TentativeBy = ReservationMaster.TentativeBy;
                        reservationMst.RegistarNo = ReservationMaster.RegistarNo;
                        reservationMst.ResBy = ReservationMaster.ResBy;
                        reservationMst.SaleAccId = ReservationMaster.SaleAccId;
                        reservationMst.FirstName = ReservationMaster.FirstName;
                        reservationMst.MiddleName = ReservationMaster.MiddleName;
                        reservationMst.LastName = ReservationMaster.LastName;
                        reservationMst.RefNo = ReservationMaster.RefNo;
                        reservationMst.NationalityId = ReservationMaster.NationalityId;
                        reservationMst.ContactNo = ReservationMaster.ContactNo;
                        reservationMst.Email = ReservationMaster.Email;
                        reservationMst.PassportNo = ReservationMaster.PassportNo;
                        reservationMst.ExpiryDate = ReservationMaster.ExpiryDate;
                        reservationMst.CreatedBy = ReservationMaster.CreatedBy;
                        reservationMst.CreatedOn = ReservationMaster.CreatedOn;
                        reservationMst.ModifiedBy = ReservationMaster.CreatedBy;
                        reservationMst.ModifiedOn = ReservationMaster.CreatedOn;
                        db.SMSA_ReservationMst_TR.Add(reservationMst );
                        db.SaveChanges();
                        result = true; strMessage = "Reservation master successfully saved.";
                        #endregion
                    }

                    #region Add Hotel Allotement Detail (SMSA_HotelAllotmentDtl_TR)
                    foreach (ReservationDtl item in ReservationMaster.ReservationDtl)
                    {
                        SMSA_ReservationDtl_TR reservationDtl = new SMSA_ReservationDtl_TR();

                        if (item.TotalAmount != null && item.NetAmount != null)
                        {
                            reservationDtl.ResId = reservationMst.ResId;
                            reservationDtl.Source = item.Source;
                            reservationDtl.CityId = item.CityId;
                            reservationDtl.AllotmentId = item.AllotmentId;
                            if (item.AllotmentId != null && item.HotelId == null)
                            {
                                reservationDtl.HotelId = item.AllotmentId;  //HotelId
                            }
                            else
                            {
                                reservationDtl.HotelId = item.HotelId;  //HotelId
                            }                            
                            reservationDtl.HViewId = item.HViewId;
                            reservationDtl.RoomTypeId = item.RoomTypeId;
                            reservationDtl.CheckIn = item.CheckIn;
                            reservationDtl.CheckOut = item.CheckOut;
                            reservationDtl.TotalNights = item.TotalNights;
                            reservationDtl.Rooms = item.Rooms;
                            reservationDtl.RatePerNight = item.RatePerNight;
                            reservationDtl.Adult = item.Adult;
                            reservationDtl.TotalAmount = item.TotalAmount;
                            reservationDtl.MealTypeId = item.MealTypeId;
                            reservationDtl.MealCount = item.MealCount;
                            reservationDtl.TotalMeal = item.TotalMeal;
                            reservationDtl.Discount = item.Discount;
                            reservationDtl.Commission = item.Commission;
                            reservationDtl.NetAmount = item.NetAmount;
                            db.SMSA_ReservationDtl_TR.Add(reservationDtl);
                            db.SaveChanges();
                            result = true; strMessage = "Reservation detail successfully saved.";
                        }

                    }
                    #endregion

                    result = true; strMessage = "Reservation master/detail successfully saved.";
                }
                return Convert.ToInt32(ReservationMaster.ResId);
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateReservationMst(ReservationMst ReservationMaster)
        {
            try
            {
                var objReservation = db.SMSA_ReservationMst_TR.Where(x => x.ResId == ReservationMaster.ResId).FirstOrDefault();
                objReservation.ResType = ReservationMaster.ResType;
                db.Entry(objReservation).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteReservationMstDtl(SMSA_ReservationMst_TR Reservation, int Code)
        {
            try
            {
                bool result = false; string strMessage = "";
                var resp = db.SMSA_ReservationDtl_TR.Where(x => x.ResId == Code).ToList();
                if (resp.Count() > 0)
                {
                    result = true; strMessage = "Child record is already exist!";
                    return;
                }
                else
                {
                    var respReservationDtl = db.SMSA_ReservationDtl_TR.Where(x => x.ResId == Code).ToList();
                    if (respReservationDtl != null)
                        db.SMSA_ReservationDtl_TR.RemoveRange(respReservationDtl);

                    var resqReservationMst = db.SMSA_ReservationMst_TR.Where(x => x.ResId == Code).FirstOrDefault();
                    db.SMSA_ReservationMst_TR.Remove(resqReservationMst);
                    db.SaveChanges();
                    result = true; strMessage = "Reservation master/deatail successfully delete.";
                }


            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public List<V_RESERVATIONS_TR> GetALLReservationList()
        {
            var resp = db.V_RESERVATIONS_TR.ToList();
            return resp;
        }
        #endregion
    }
}
