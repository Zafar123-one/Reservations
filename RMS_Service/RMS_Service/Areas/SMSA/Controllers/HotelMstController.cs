using RMS_Service.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Web.Http;

namespace RMS_Service.Areas.SMSA.Controllers
{
    public class HotelMstController : ApiController
    {
        RVSEntities db = new RVSEntities();
        #region HotelMst (SMSA_HotelMst_ST)
        public List<HotelMst> GetAllHotelMst()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_HotelMst_ST.Select(x => new HotelMst()
            {
                HotelId = x.HotelId,
                OrgID = x.OrgId,                
                CompanyID = x.CompanyId,
                Title = x.Title,
                HotelName = x.HotelName,
                ContactPerson = x.ContactPerson,
                Email = x.Email,
                Address = x.Address,
                CityId = x.CityId,
                CountryId = x.CountryId,
                MobileNo = x.MobileNo,
                PhoneNo = x.PhoneNo,
                HCategoryId = x.HCategoryId,
                TotalFloor = x.TotalFloor,
                TotalRoom = x.TotalRoom,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn

            }).ToList();
            resp.Select(x => x.Category = db.SMSA_HotelCategory_ST.Where(s => s.HCategoryId == x.HCategoryId).Select(s => s.Description).FirstOrDefault()).ToList();
            resp.Select(x => x.Country = db.SMSA_Country_ST.Where(s => s.CountryID == x.CountryId).Select(s => s.CountryName).FirstOrDefault()).ToList();
            resp.Select(x => x.City = db.SMSA_City_ST.Where(s => s.CityID == x.CityId).Select(s => s.CityName).FirstOrDefault()).ToList();
            resp.Select(x => x.Organization = db.SMSA_Organization_ST.Where(s => s.OrgID == x.OrgID).Select(s => s.Title).FirstOrDefault()).ToList();
            resp.Select(x => x.CompanyName = db.SMSA_CompanyMst_ST.Where(s => s.CompanyID == x.CompanyID).Select(s => s.CompanyName).FirstOrDefault()).ToList();

            return resp;
        }
        public HotelMst GetHotelMstById(int id)
        {
            try
            {

                HotelMst hotelMst = new HotelMst();
                hotelMst.HotelRooms = new List<HotelRooms>();
                hotelMst.HotelBanks = new List<HotelBanks>();
                hotelMst.HotelMeal = new List<HotelMeal>();
                if (id > 0)
                {
                    #region Hotel Master (SMSA_HotelMst_ST)
                    db.Configuration.ProxyCreationEnabled = false;
                    var respHotelMst = db.SMSA_HotelMst_ST.Where(x => x.HotelId == id).FirstOrDefault();
                    respHotelMst.SMSA_HotelBanks_ST = db.SMSA_HotelBanks_ST.Where(s => s.HotelId == respHotelMst.HotelId).ToList();
                    respHotelMst.SMSA_HotelMeal_ST = db.SMSA_HotelMeal_ST.Where(s => s.HotelId == respHotelMst.HotelId).ToList();
                    respHotelMst.SMSA_HotelRooms_ST = db.SMSA_HotelRooms_ST.Where(s => s.HotelId == respHotelMst.HotelId).ToList();

                    hotelMst.HotelId = respHotelMst.HotelId;
                    hotelMst.OrgID = respHotelMst.OrgId;
                    hotelMst.CompanyID = respHotelMst.CompanyId;
                    hotelMst.Title = respHotelMst.Title;
                    hotelMst.HotelName = respHotelMst.HotelName;
                    hotelMst.ContactPerson = respHotelMst.ContactPerson;
                    hotelMst.Email = respHotelMst.Email;
                    hotelMst.Address = respHotelMst.Address;
                    hotelMst.CityId = respHotelMst.CityId;
                    hotelMst.CountryId = respHotelMst.CountryId;
                    hotelMst.MobileNo = respHotelMst.MobileNo;
                    hotelMst.PhoneNo = respHotelMst.PhoneNo;
                    hotelMst.HCategoryId = respHotelMst.HCategoryId;
                    hotelMst.TotalFloor = respHotelMst.TotalFloor;
                    hotelMst.TotalRoom = respHotelMst.TotalRoom;
                    hotelMst.CreatedBy = respHotelMst.CreatedBy;
                    hotelMst.CreatedOn = respHotelMst.CreatedOn;
                    #endregion

                    #region Hotel Bank (SMSA_HotelBanks_ST)
                    foreach (var item in respHotelMst.SMSA_HotelBanks_ST)
                    {
                        hotelMst.HotelBanks.Add(new HotelBanks
                        {
                            HBankId = item.HBankId,
                            HotelId = item.HotelId,
                            BankId = item.BankId,
                            AccountNo = item.AccountNo,
                            IBAN = item.IBAN,
                            SwiftCode = item.SwiftCode,
                            Active = item.Active,
                            IsBilling = item.IsBilling,
                        });
                    }
                    #endregion

                    #region Hotel Meal (SMSA_HotelMeal_ST)
                    foreach (var item in respHotelMst.SMSA_HotelMeal_ST)
                    {
                        hotelMst.HotelMeal.Add(new HotelMeal
                        {
                            HMealId = item.HMealId,
                            HotelId = item.HotelId,
                            MealTypeId = item.MealTypeId,
                            Rate = item.Rate,
                            Active = item.Active,
                            EffFrom = item.EffFrom,
                            EffTo = item.EffTo,

                        });
                    }
                    #endregion

                    #region Hotel Rooms (SMSA_HotelRooms_ST)
                    foreach (var item in respHotelMst.SMSA_HotelRooms_ST)
                    {
                        hotelMst.HotelRooms.Add(new HotelRooms
                        {
                            HotelRoomId = item.HotelRoomId,
                            HotelId = item.HotelId,
                            RoomTypeId = item.RoomTypeId,
                            TotalRooms = item.TotalRooms,
                            Rate = item.Rate,
                            Active = item.Active,
                            EffFrom = item.EffFrom,
                            EffTo = item.EffTo,

                        });
                    }
                    #endregion

                    return hotelMst;
                }

                return hotelMst;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public List<HotelMst> GetHotelListById(int id)
        {

            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMSA_HotelMst_ST.Select(x => new HotelMst()
            {
                HotelId = x.HotelId,
                OrgID = x.OrgId,
                CompanyID = x.CompanyId,
                Title = x.Title,
                HotelName = x.HotelName,
                ContactPerson = x.ContactPerson,
                Email = x.Email,
                Address = x.Address,
                CityId = x.CityId,
                CountryId = x.CountryId,
                MobileNo = x.MobileNo,
                PhoneNo = x.PhoneNo,
                HCategoryId = x.HCategoryId,
                TotalFloor = x.TotalFloor,
                TotalRoom = x.TotalRoom,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn

            }).Where(x => x.CompanyID == id).ToList();
            resp.Select(x => x.Category = db.SMSA_HotelCategory_ST.Where(s => s.HCategoryId == x.HCategoryId).Select(s => s.Description).FirstOrDefault()).ToList();
            resp.Select(x => x.Country = db.SMSA_Country_ST.Where(s => s.CountryID == x.CountryId).Select(s => s.CountryName).FirstOrDefault()).ToList();
            resp.Select(x => x.City = db.SMSA_City_ST.Where(s => s.CityID == x.CityId).Select(s => s.CityName).FirstOrDefault()).ToList();
            resp.Select(x => x.Organization = db.SMSA_Organization_ST.Where(s => s.OrgID == x.OrgID).Select(s => s.Title).FirstOrDefault()).ToList();
            resp.Select(x => x.CompanyName = db.SMSA_CompanyMst_ST.Where(s => s.CompanyID == x.CompanyID).Select(s => s.CompanyName).FirstOrDefault()).ToList();

            return resp;
        }
        public int InsertHotelMstDtl(HotelMst HotelMaster)
        {
            try
            {
                bool result = false; string strMessage = "";
                SMSA_HotelMst_ST hotelMst = new SMSA_HotelMst_ST();
                if (HotelMaster.HotelId > 0)// Edit
                {
                    #region Update Hotel Master (SMSA_HotelMst_ST)
                    hotelMst.HotelId = HotelMaster.HotelId;
                    hotelMst.OrgId = HotelMaster.OrgID;
                    hotelMst.CompanyId = HotelMaster.CompanyID;
                    hotelMst.Title = HotelMaster.Title;
                    hotelMst.HotelName = HotelMaster.HotelName;
                    hotelMst.ContactPerson = HotelMaster.ContactPerson;
                    hotelMst.Email = HotelMaster.Email;
                    hotelMst.Address = HotelMaster.Address;
                    hotelMst.CityId = HotelMaster.CityId;
                    hotelMst.CountryId = HotelMaster.CountryId;
                    hotelMst.MobileNo = HotelMaster.MobileNo;
                    hotelMst.PhoneNo = HotelMaster.PhoneNo;
                    hotelMst.HCategoryId = HotelMaster.HCategoryId;
                    hotelMst.TotalFloor = HotelMaster.TotalFloor;
                    hotelMst.TotalRoom = HotelMaster.TotalRoom;
                    hotelMst.CreatedBy = HotelMaster.CreatedBy;
                    hotelMst.CreatedOn = HotelMaster.CreatedOn;
                    db.Entry(hotelMst).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                    result = true; strMessage = "Hotel master successfully updated.";
                    #endregion

                    #region Add/Update Hotel Banks (SMSA_HotelBanks_ST) 
                    foreach (HotelBanks item in HotelMaster.HotelBanks)
                    {
                        SMSA_HotelBanks_ST hotelBanks = new SMSA_HotelBanks_ST();

                        if (item.HBankId > 0)
                        {
                            hotelBanks.HotelId = hotelMst.HotelId;
                            hotelBanks.HBankId = item.HBankId;
                            hotelBanks.BankId = item.BankId;
                            hotelBanks.AccountNo = item.AccountNo;
                            hotelBanks.IBAN = item.IBAN;
                            hotelBanks.SwiftCode = item.SwiftCode;
                            hotelBanks.Active = item.Active;
                            hotelBanks.IsBilling = item.IsBilling;
                            db.Entry(hotelBanks).State = System.Data.Entity.EntityState.Modified;
                            db.SaveChanges();
                            result = true; strMessage = "Hotel Banks successfully updated.";
                        }
                        else
                        {
                            if (item.BankId != null && item.AccountNo != null)
                            {
                                hotelBanks.HotelId = HotelMaster.HotelId;
                                hotelBanks.BankId = item.BankId;
                                hotelBanks.AccountNo = item.AccountNo;
                                hotelBanks.IBAN = item.IBAN;
                                hotelBanks.SwiftCode = item.SwiftCode;
                                hotelBanks.Active = item.Active;
                                hotelBanks.IsBilling = item.IsBilling;
                                db.SMSA_HotelBanks_ST.Add(hotelBanks);
                                db.SaveChanges();
                                result = true; strMessage = "Hotel Banks successfully saved.";
                            }
                        }

                    }
                    #endregion

                    #region Add/Update Hotel Meal (SMSA_HotelMeal_ST) 
                    foreach (HotelMeal item in HotelMaster.HotelMeal)
                    {
                        SMSA_HotelMeal_ST hotelMeal = new SMSA_HotelMeal_ST();

                        if (item.HMealId > 0)
                        {
                            hotelMeal.HotelId = hotelMst.HotelId;
                            hotelMeal.HMealId = item.HMealId;
                            hotelMeal.MealTypeId = item.MealTypeId;
                            hotelMeal.Rate = item.Rate;
                            hotelMeal.Active = item.Active;
                            hotelMeal.EffFrom = item.EffFrom;
                            hotelMeal.EffTo = item.EffTo;
                            db.Entry(hotelMeal).State = System.Data.Entity.EntityState.Modified;
                            db.SaveChanges();
                            result = true; strMessage = "Hotel Meal successfully updated.";
                        }
                        else
                        {
                            if (item.MealTypeId != null && item.Rate != null)
                            {
                                hotelMeal.HotelId = HotelMaster.HotelId;
                                hotelMeal.MealTypeId = item.MealTypeId;
                                hotelMeal.Rate = item.Rate;
                                hotelMeal.Active = item.Active;
                                hotelMeal.EffFrom = item.EffFrom;
                                hotelMeal.EffTo = item.EffTo;
                                db.SMSA_HotelMeal_ST.Add(hotelMeal);
                                db.SaveChanges();
                                result = true; strMessage = "Hotel Meal successfully saved.";
                            }
                        }

                    }
                    #endregion

                    #region Add/Update Hotel Rooms (SMSA_HotelRooms_ST) 
                    foreach (HotelRooms item in HotelMaster.HotelRooms)
                    {
                        SMSA_HotelRooms_ST hotelRooms = new SMSA_HotelRooms_ST();

                        if (item.HotelRoomId > 0)
                        {
                            hotelRooms.HotelId = hotelMst.HotelId;
                            hotelRooms.HotelRoomId = item.HotelRoomId;
                            hotelRooms.RoomTypeId = item.RoomTypeId;
                            hotelRooms.TotalRooms = item.TotalRooms;
                            hotelRooms.Rate = item.Rate;
                            hotelRooms.Active = item.Active;
                            hotelRooms.EffFrom = item.EffFrom;
                            hotelRooms.EffTo = item.EffTo;
                            db.Entry(hotelRooms).State = System.Data.Entity.EntityState.Modified;
                            db.SaveChanges();
                            result = true; strMessage = "Hotel Rooms successfully updated.";
                        }
                        else
                        {
                            if (item.RoomTypeId != null && item.TotalRooms != null)
                            {
                                hotelRooms.HotelId = HotelMaster.HotelId;
                                hotelRooms.RoomTypeId = item.RoomTypeId;
                                hotelRooms.TotalRooms = item.TotalRooms;
                                hotelRooms.Rate = item.Rate;
                                hotelRooms.Active = item.Active;
                                hotelRooms.EffFrom = item.EffFrom;
                                hotelRooms.EffTo = item.EffTo;
                                db.SMSA_HotelRooms_ST.Add(hotelRooms);
                                db.SaveChanges();
                                result = true; strMessage = "Hotel Rooms successfully saved.";
                            }
                        }

                    }
                    #endregion

                    #region Add/Update Sub Account (FNGL_SubAccounts_ST)
                    var accountMst = db.FNGL_SubAccounts_ST.Where(x => x.ParentActId == HotelMaster.HotelId).FirstOrDefault();                    
                    accountMst.SubActName = HotelMaster.HotelName;
                    accountMst.ModifyBy = HotelMaster.CreatedBy;
                    accountMst.ModifyOn = DateTime.Now;
                    db.FNGL_SubAccounts_ST.Add(accountMst);
                    db.SaveChanges();
                    #endregion                    

                }
                else
                {                    
                    #region Add Hotel Master (SMSA_HotelMst_ST)
                    hotelMst.OrgId = HotelMaster.OrgID;
                    hotelMst.CompanyId = HotelMaster.CompanyID;                    
                    hotelMst.Title = HotelMaster.Title;
                    hotelMst.HotelName = HotelMaster.HotelName;
                    hotelMst.ContactPerson = HotelMaster.ContactPerson;
                    hotelMst.Email = HotelMaster.Email;
                    hotelMst.Address = HotelMaster.Address;
                    hotelMst.CityId = HotelMaster.CityId;
                    hotelMst.CountryId = HotelMaster.CountryId;
                    hotelMst.MobileNo = HotelMaster.MobileNo;
                    hotelMst.PhoneNo = HotelMaster.PhoneNo;
                    hotelMst.HCategoryId = HotelMaster.HCategoryId;
                    hotelMst.TotalFloor = HotelMaster.TotalFloor;
                    hotelMst.TotalRoom = HotelMaster.TotalRoom;
                    hotelMst.CreatedBy = HotelMaster.CreatedBy;
                    hotelMst.CreatedOn = HotelMaster.CreatedOn;
                    db.SMSA_HotelMst_ST.Add(hotelMst);
                    db.SaveChanges();
                    result = true; strMessage = "Hotel Master successfully saved.";
                    #endregion                    

                    #region Add Hotel Banks (SMSA_HotelBanks_ST)
                    foreach (HotelBanks item in HotelMaster.HotelBanks)
                    {
                        SMSA_HotelBanks_ST hotelBanks = new SMSA_HotelBanks_ST();

                        if (item.BankId != null && item.AccountNo != null)
                        {
                            hotelBanks.HotelId = hotelMst.HotelId;
                            hotelBanks.BankId = item.BankId;
                            hotelBanks.AccountNo = item.AccountNo;
                            hotelBanks.IBAN = item.IBAN;
                            hotelBanks.SwiftCode = item.SwiftCode;
                            hotelBanks.Active = item.Active;
                            hotelBanks.IsBilling = item.IsBilling;
                            db.SMSA_HotelBanks_ST.Add(hotelBanks);
                            db.SaveChanges();
                            result = true; strMessage = "Hotel Banks successfully saved.";
                        }

                    }
                    #endregion

                    #region Add Hotel Meal (SMSA_HotelMeal_ST)
                    foreach (HotelMeal item in HotelMaster.HotelMeal)
                    {
                        SMSA_HotelMeal_ST hotelMeal = new SMSA_HotelMeal_ST();

                        if (item.MealTypeId != null && item.Rate != null)
                        {
                            hotelMeal.HotelId = hotelMst.HotelId;
                            hotelMeal.MealTypeId = item.MealTypeId;
                            hotelMeal.Rate = item.Rate;
                            hotelMeal.Active = item.Active;
                            hotelMeal.EffFrom = item.EffFrom;
                            hotelMeal.EffTo = item.EffTo;
                            db.SMSA_HotelMeal_ST.Add(hotelMeal);
                            db.SaveChanges();
                            result = true; strMessage = "Hotel Meal successfully saved.";
                        }

                    }
                    #endregion

                    #region Add Hotel Rooms (SMSA_HotelRooms_ST)
                    foreach (HotelRooms item in HotelMaster.HotelRooms)
                    {
                        SMSA_HotelRooms_ST hotelRooms = new SMSA_HotelRooms_ST();

                        if (item.RoomTypeId != null && item.TotalRooms != null)
                        {
                            hotelRooms.HotelId = hotelMst.HotelId;
                            hotelRooms.RoomTypeId = item.RoomTypeId;
                            hotelRooms.TotalRooms = item.TotalRooms;
                            hotelRooms.Rate = item.Rate;
                            hotelRooms.Active = item.Active;
                            hotelRooms.EffFrom = item.EffFrom;
                            hotelRooms.EffTo = item.EffTo;
                            db.SMSA_HotelRooms_ST.Add(hotelRooms);
                            db.SaveChanges();
                            result = true; strMessage = "Hotel Rooms successfully saved.";
                        }

                    }
                    #endregion

                    #region Add Sub Account (FNGL_SubAccounts_ST)
                    FNGL_SubAccounts_ST accountMst = new FNGL_SubAccounts_ST();                    
                    accountMst.ParentActId = hotelMst.HotelId;
                    accountMst.SubActName = HotelMaster.HotelName;
                    accountMst.SubActType = "Self Booking";
                    accountMst.IsActive = "Y";
                    accountMst.CreatedBy = HotelMaster.CreatedBy;
                    accountMst.CreatedOn = DateTime.Now;
                    db.FNGL_SubAccounts_ST.Add(accountMst);
                    db.SaveChanges();                    
                    #endregion

                    result = true; strMessage = "Hotel Master/Detail successfully saved.";
                }
                return Convert.ToInt32(HotelMaster.HotelId);
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void DeleteHotelMstDtl(SMSA_HotelMst_ST HotelMst, int Code)
        {
            try
            {
                var respBanks = db.SMSA_HotelBanks_ST.Where(x => x.HotelId == Code).ToList();
                if (respBanks != null)
                    db.SMSA_HotelBanks_ST.RemoveRange(respBanks);

                var respMeal = db.SMSA_HotelMeal_ST.Where(x => x.HotelId == Code).ToList();
                if (respMeal != null)
                    db.SMSA_HotelMeal_ST.RemoveRange(respMeal);

                var respRooms = db.SMSA_HotelRooms_ST.Where(x => x.HotelId == Code).ToList();
                if (respRooms != null)
                    db.SMSA_HotelRooms_ST.RemoveRange(respRooms);

                var resqHotelMst = db.SMSA_HotelMst_ST.Where(x => x.HotelId == Code).FirstOrDefault();
                db.SMSA_HotelMst_ST.Remove(resqHotelMst);
                db.SaveChanges();

            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public int GetMaxHotelMstCode()
        {
            int resp = Convert.ToInt32(db.SMSA_HotelMst_ST.Select(x => x.HotelId).DefaultIfEmpty(0).Max());
            return resp;
        }
        #endregion
    }
}
