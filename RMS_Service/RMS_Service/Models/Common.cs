using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RMS_Service.Models;

namespace RMS_Service.Models
{
    public class Common
    {
       
    }

    public class Country
    {
        public int CountryID { get; set; }
        public string Title { get; set; }
        public string CountryName { get; set; }
        public string CountryCode { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
    }

    public class City
    {
        public int CityID { get; set; }
        public string Title { get; set; }
        public string CityName { get; set; }
        public string Country { get; set; }
        public Nullable<int> CountryID { get; set; }
        public Nullable<int> CreateBy { get; set; }
        public Nullable<System.DateTime> CreateOn { get; set; }
    }
    public class Company
    {
        public int OrgID { get; set; }
        public string Organization { get; set; }
        public int CompanyID { get; set; }
        public string CompanyName { get; set; }
        public string logoPath { get; set; }
        public string EstID { get; set; }
        public Nullable<int> TotalEmp { get; set; }
        public string Activity { get; set; }
        public string Salutation { get; set; }
        public string ContactPerson { get; set; }
        public string UserName { get; set; }
        public string Address { get; set; }
        public string Area { get; set; }
        public int CityID { get; set; }
        public string Phone { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string VerifyEmail { get; set; }
        public Nullable<int> SaleAccId { get; set; }
        public string IsActive { get; set; }
        public string IsApproved { get; set; }
        public string Terms { get; set; }
        public Nullable<decimal> Balance { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<System.DateTime> ModifyOn { get; set; }
        public Nullable<int> ModifyBy { get; set; }
    }

    public class HotelCategory
    {
    public int HCategoryId { get; set; }
    public Nullable<int> CompanyId { get; set; }
    public string Description { get; set; }
    public Nullable<bool> Active { get; set; }
    public string Company { get; set; }
    }


    public class Bank
    {
        public int BankId { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string RoutingCode { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }

    }


    public class HotelViews
    {
        public int HViewId { get; set; }
        public Nullable<int> CompanyId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Company { get; set; }

    }

    public class MealType
    {
        public int MealTypeId { get; set; }
        public Nullable<int> OrgID { get; set; }
        public string Organization { get; set; }
        public Nullable<int> CompanyID { get; set; }
        public string CompanyName { get; set; }
        public Nullable<int> HotelId { get; set; }
        public string HotelName { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Nullable<decimal> Rate { get; set; }
        public Nullable<bool> Active { get; set; }



    }
    public class Organization
    {
        public int OrgID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string UserName { get; set; }
        public Nullable<int> SaleAccId { get; set; }
        public string Reference { get; set; }
        public string OrgType { get; set; }
        public string Status { get; set; }
        public string Reason { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }



    }

    public class Roles
    {
        public System.Guid RoleId { get; set; }
        public string RoleName { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public string Header { get; set; }
        public string FormName { get; set; }



    }

    public class RoomType
    {
        public int RoomTypeId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Nullable<int> MaxPerson { get; set; }
        public Nullable<bool> Active { get; set; }



    }

    public class Seasons
    {
        public int SeasonId { get; set; }
        public string SeasonName { get; set; }



    }


    public class UserMst
    {
        public int UserId { get; set; }
        public Nullable<int> UserTypeId { get; set; }
        public Nullable<int> OrgId { get; set; }
        public Nullable<int> CompanyId { get; set; }
        public string UserName { get; set; }
        public Nullable<int> Salutation { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Mobile { get; set; }
        public string ZipCode { get; set; }
        public Nullable<System.DateTime> LoginDate { get; set; }
        public Nullable<System.DateTime> CreateOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> SACId { get; set; }
    }

    public class UserAccess
    {
        public int CoAccId { get; set; }
        public int UserTypeId { get; set; }
        public int UserId { get; set; }
        public string Allow { get; set; }
    }

    public class UserType
    {
        public int UserTypeId { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
    }

    public class UserTypeAccess
    {
        public int AccessId { get; set; }
        public Nullable<int> UserTypeId { get; set; }
        public string AccessType { get; set; }
        public string Description { get; set; }
        public string Allow { get; set; }
        public Nullable<System.Guid> RoleId { get; set; }
    }

    public class Menu
    {
        public int MenuId { get; set; }
        public Nullable<int> ParentMenuId { get; set; }
        public string MenuType { get; set; }
        public string MenuDescription { get; set; }
        public string IconPath { get; set; }
        public Nullable<int> MenuSeq { get; set; }
        public string urlPath { get; set; }
        public string DefaultValue { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public string RoleName { get; set; }
        public string LocalizeId { get; set; }
    }

    public class SalesAccount
    {
        public int SaleAccId { get; set; }
        public string SaleAccount { get; set; }
        public Nullable<int> OrgId { get; set; }
        public string Organization { get; set; }
        public Nullable<int> CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string AccountType { get; set; }
        public Nullable<int> ParentSaleId { get; set; }
        public string ParentSale { get; set; }
        public string Address { get; set; }
        public string Area { get; set; }
        public string Phone { get; set; }
        public string Mobile { get; set; }
        public Nullable<decimal> CreditLimit { get; set; }
        public string IBAN { get; set; }
        public string AccountNo { get; set; }
        public string SwiftCode { get; set; }
        public Nullable<int> BankId { get; set; }
        public string Bank { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
    }
    public class Nationalitys
    {
        public int NationalityId { get; set; }
        public string Nationality { get; set; }
    }

    public partial class VisitorType
    {
        public int VisitorTypeId { get; set; }
        public string VisitorTypeName { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
    }

    public partial class VehicleType
    {
        public int VehicleTypeId { get; set; }
        public string VehicleTypeName { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
    }

    public partial class Visitor
    {
        public int VisitorId { get; set; }
        public Nullable<int> VisitorTypeId { get; set; }
        public string VisitorName { get; set; }
        public string Contact { get; set; }
        public string PurposeofVisit { get; set; }
        public Nullable<int> VehicleTypeId { get; set; }
        public string VehicleNo { get; set; }
        public Nullable<System.DateTime> VisitStartDate { get; set; }
        public Nullable<System.DateTime> VisitEndDate { get; set; }
        public Nullable<bool> IsAdult { get; set; }
        public string NationalCardNo { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public string VisitorTypeName { get; set; }
        public string VehicleTypeName { get; set; }

    }

    public partial class HeadAccounts
    {
        public long ChartOfAccountID { get; set; }
        public string AccountCode { get; set; }
        public string GroupAct { get; set; }
        public string AccountName { get; set; }
        public string AccountType { get; set; }
        public string AccountNature { get; set; }
        public Nullable<decimal> ActLevelDigit { get; set; }
        public string RelatedAccount { get; set; }
        public string RelatedTaxAccount { get; set; }
        public string PartyBookAccount { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string ContactPerson { get; set; }
        public string MobileNo { get; set; }
        public string GstNo { get; set; }
        public string NtnNo { get; set; }
        public Nullable<decimal> CreditDays { get; set; }
        public Nullable<decimal> CreditLimit { get; set; }
        public Nullable<decimal> January { get; set; }
        public Nullable<decimal> Febuary { get; set; }
        public Nullable<decimal> March { get; set; }
        public Nullable<decimal> April { get; set; }
        public Nullable<decimal> May { get; set; }
        public Nullable<decimal> June { get; set; }
        public Nullable<decimal> July { get; set; }
        public Nullable<decimal> August { get; set; }
        public Nullable<decimal> September { get; set; }
        public Nullable<decimal> October { get; set; }
        public Nullable<decimal> November { get; set; }
        public Nullable<decimal> December { get; set; }
        public string Remarks { get; set; }
        public string Cancel { get; set; }
        public Nullable<decimal> ClosingBalance { get; set; }
        public Nullable<int> TaxType { get; set; }
        public Nullable<decimal> LcValue { get; set; }
        public string Currency { get; set; }
        public Nullable<decimal> CloseLC { get; set; }
        public string LCType { get; set; }
        public Nullable<System.DateTime> MaturityDate { get; set; }
        public string SectorCode { get; set; }
        public Nullable<decimal> Opening_Debit { get; set; }
        public Nullable<decimal> Opening_Credit { get; set; }
        public string Old_Code { get; set; }
        public string Swift_Code { get; set; }
        public string Account_Title { get; set; }
        public string Account_No { get; set; }
        public string Branch_Name { get; set; }
        public string Bank_Name { get; set; }
    }

    public class AllotmentMst
    {
        public int AllotmentId { get; set; }
        public Nullable<int> HotelId { get; set; }
        public string Hotel { get; set; }
        public Nullable<int> SaleAccId { get; set; }
        public string SaleAccount { get; set; }
        public Nullable<int> AllotedRooms { get; set; }
        public Nullable<bool> Active { get; set; }
        public Nullable<System.DateTime> EffFrom { get; set; }
        public Nullable<System.DateTime> EffTo { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public List<AllotmentDtl> AllotmentDtl { get; set; }

    }

    public class AllotmentDtl
    {
        public int AllotmentDtlId { get; set; }
        public Nullable<int> AllotementId { get; set; }
        public string Title { get; set; }
        public Nullable<int> RoomTypeId { get; set; }
        public Nullable<int> TotalRooms { get; set; }
        public Nullable<int> ConsumedRooms { get; set; }
        public Nullable<int> HViewId { get; set; }
        public Nullable<int> MealTypeId { get; set; }
        public Nullable<decimal> MealAmount { get; set; }
        public Nullable<int> TotalNights { get; set; }
        public Nullable<decimal> RatePerNight { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
        public Nullable<decimal> NetTotal { get; set; }
        public Nullable<System.DateTime> EffFrom { get; set; }
        public Nullable<System.DateTime> EffTo { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
       

    }

    public class ReservationMst
    {
        public int ResId { get; set; }
        public Nullable<System.DateTime> ResDate { get; set; }
        public string ResType { get; set; }
        public Nullable<System.DateTime> TentativeOn { get; set; }
        public string TentativeBy { get; set; }
        public string RegistarNo { get; set; }
        public string ResBy { get; set; }
        public Nullable<int> SaleAccId { get; set; }
        public string SaleAccount { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string RefNo { get; set; }
        public Nullable<int> NationalityId { get; set; }
        public string Nationality { get; set; }
        public string ContactNo { get; set; }
        public string Email { get; set; }
        public string PassportNo { get; set; }
        public Nullable<System.DateTime> ExpiryDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public List<ReservationDtl> ReservationDtl { get; set; }
    }

    public class ReservationDtl
    {
        public int ResDtlId { get; set; }
        public Nullable<int> ResId { get; set; }
        public string Source { get; set; }
        public Nullable<int> CityId { get; set; }
        public Nullable<int> HotelId { get; set; }
        public Nullable<int> HViewId { get; set; }
        public Nullable<int> RoomTypeId { get; set; }
        public Nullable<System.DateTime> CheckIn { get; set; }
        public Nullable<System.DateTime> CheckOut { get; set; }
        public Nullable<int> TotalNights { get; set; }
        public Nullable<int> Rooms { get; set; }
        public Nullable<decimal> RatePerNight { get; set; }
        public Nullable<int> Adult { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
        public Nullable<int> MealTypeId { get; set; }
        public Nullable<int> MealCount { get; set; }
        public Nullable<decimal> TotalMeal { get; set; }
        public Nullable<decimal> Discount { get; set; }
        public Nullable<decimal> Commission { get; set; }
        public Nullable<decimal> NetAmount { get; set; }

        public Nullable<int> AllotmentId { get; set; }
    }
    public class AllotementHotel
    {
        public int AllotmentId { get; set; }
        public Nullable<int> HotelId { get; set; }
        public string HotelName { get; set; }
    }

    public class HotelMst
    {
        public int HotelId { get; set; }
        public string Title { get; set; }
        public string HotelName { get; set; }
        public Nullable<int> OrgID { get; set; }
        public string Organization { get; set; }
        public Nullable<int> CompanyID { get; set; }
        public string CompanyName { get; set; }
        public Nullable<int> HCategoryId { get; set; }
        public string Category { get; set; }
        public Nullable<int> TotalFloor { get; set; }
        public Nullable<int> TotalRoom { get; set; }
        public string ContactPerson { get; set; }
        public string Address { get; set; }
        public Nullable<int> CityId { get; set; }
        public string City { get; set; }
        public Nullable<int> CountryId { get; set; }
        public string Country { get; set; }
        public string PhoneNo { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public List<HotelRooms> HotelRooms { get; set; }
        public List<HotelMeal> HotelMeal { get; set; }
        public List<HotelBanks> HotelBanks { get; set; }


    }

    public class HotelBanks
    {
        public int HBankId { get; set; }
        public Nullable<int> BankId { get; set; }
        public string AccountNo { get; set; }
        public string IBAN { get; set; }
        public string SwiftCode { get; set; }
        public Nullable<bool> Active { get; set; }
        public Nullable<bool> IsBilling { get; set; }
        public Nullable<int> HotelId { get; set; }

    }

    public class HotelMeal
    {
        public int HMealId { get; set; }
        public Nullable<int> MealTypeId { get; set; }
        public Nullable<decimal> Rate { get; set; }
        public Nullable<bool> Active { get; set; }
        public Nullable<System.DateTime> EffFrom { get; set; }
        public Nullable<System.DateTime> EffTo { get; set; }
        public Nullable<int> HotelId { get; set; }

    }

    public class HotelRooms
    {
        public int HotelRoomId { get; set; }
        public Nullable<int> RoomTypeId { get; set; }
        public Nullable<int> TotalRooms { get; set; }
        public Nullable<decimal> Rate { get; set; }
        public Nullable<bool> Active { get; set; }
        public Nullable<System.DateTime> EffFrom { get; set; }
        public Nullable<System.DateTime> EffTo { get; set; }
        public Nullable<int> HotelId { get; set; }

    }

    public class Booking
    {
        public int BookingId { get; set; }
        public Nullable<int> ResId { get; set; }
        public Nullable<System.DateTime> ConfirmedOn { get; set; }
        public Nullable<int> ConfirmedBy { get; set; }
        //public List<V_RESERVATIONS_TR_LIST> V_RESERVATIONS_TR_LIST { get; set; }
    }

    public class Accounts
    {
        public int AccountId { get; set; }
        public Nullable<int> MainAccountId { get; set; }
        public Nullable<int> SubAccountId { get; set; }
        public Nullable<System.DateTime> EntryDate { get; set; }
        public string AccountName { get; set; }
        public Nullable<decimal> Credit { get; set; }
        public Nullable<decimal> Debit { get; set; }
        public Nullable<decimal> Balance { get; set; }        
        public string MainAccountName { get; set; }
        public string SubAccountName { get; set; }
    }

    public class ControlAccounts
    {
        public int ControlAccountId { get; set; }
        public Nullable<long> ChartOfAccountID { get; set; }
        public string AccountCode { get; set; }
        public string GroupAct { get; set; }
        public string AccountName { get; set; }
        public Nullable<decimal> ActLevelDigit { get; set; }
        public string ChartofActName { get; set; }
    }

    public class SubAccounts
    {
        public int SubAccountId { get; set; }
        public Nullable<int> ParentActId { get; set; }
        public string SubActName { get; set; }
        public string SubActType { get; set; }
        public string IsActive { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifyBy { get; set; }
        public Nullable<System.DateTime> ModifyOn { get; set; }
    }

    public class MainAccounts
    {
        public int MainAccountId { get; set; }
        public Nullable<int> ControlAccountId { get; set; }
        public string AccountCode { get; set; }
        public string GroupAct { get; set; }
        public string AccountName { get; set; }
        public Nullable<decimal> ActLevelDigit { get; set; }
        public string ControlAccountName { get; set; }
    }

    public  class V_RESERVATIONS_TR_LIST
    {
        public int ResId { get; set; }
        public Nullable<System.DateTime> ResDate { get; set; }
        public string ResType { get; set; }
        public Nullable<System.DateTime> TentativeOn { get; set; }
        public string TentativeBy { get; set; }
        public string RegistarNo { get; set; }
        public string ResBy { get; set; }
        public Nullable<int> SaleAccId { get; set; }
        public string SaleAccount { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string RefNo { get; set; }
        public Nullable<int> NationalityId { get; set; }
        public string Nationality { get; set; }
        public string ContactNo { get; set; }
        public string Email { get; set; }
        public string PassportNo { get; set; }
        public Nullable<System.DateTime> ExpiryDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public string UserCreated { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public string UserModified { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<bool> IsDelete { get; set; }
        public int ResDtlId { get; set; }
        public string Sources { get; set; }
        public Nullable<int> AllotmentId { get; set; }
        public Nullable<int> CityId { get; set; }
        public string City { get; set; }
        public Nullable<int> HotelId { get; set; }
        public string Hotel { get; set; }
        public Nullable<int> HViewId { get; set; }
        public string View_Desc { get; set; }
        public Nullable<int> RoomTypeId { get; set; }
        public string Room_Desc { get; set; }
        public Nullable<System.DateTime> CheckIn { get; set; }
        public Nullable<System.DateTime> CheckOut { get; set; }
        public Nullable<int> TotalNights { get; set; }
        public Nullable<int> Rooms { get; set; }
        public Nullable<decimal> RatePerNight { get; set; }
        public Nullable<int> Adult { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
        public Nullable<int> MealTypeId { get; set; }
        public string Meal_Desc { get; set; }
        public Nullable<int> MealCount { get; set; }
        public Nullable<decimal> TotalMeal { get; set; }
        public Nullable<decimal> Discount { get; set; }
        public Nullable<decimal> Commission { get; set; }
        public Nullable<decimal> NetAmount { get; set; }
        public int BookingId { get; set; }
        public Nullable<int> BookingResId { get; set; }
        public Nullable<System.DateTime> ConfirmedOn { get; set; }
        public Nullable<int> ConfirmedBy { get; set; }
        public string FullName { get; set; }

    }

    public class InvoiceReservation
    {
        public Nullable<System.DateTime> ResDate { get; set; }
        public string ResType { get; set; }
        public Nullable<System.DateTime> TentativeOn { get; set; }
        public string TentativeBy { get; set; }
        public string RegistarNo { get; set; }
        public string ResBy { get; set; }
        public Nullable<int> SaleAccId { get; set; }
        public string saleAccount { get; set; }
        public string Name { get; set; }
        public string RefNo { get; set; }
        public string NatioNality { get; set; }
        public string ContactNo { get; set; }
        public string Email { get; set; }
        public string PassportNo { get; set; }
        public Nullable<System.DateTime> ExpiryDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public string Source { get; set; }
        public string CityName { get; set; }
        public string HotelName { get; set; }
        public string HotelView { get; set; }
        public string RoomType { get; set; }
        public Nullable<System.DateTime> CheckIn { get; set; }
        public Nullable<System.DateTime> CheckOut { get; set; }
        public Nullable<int> TotalNights { get; set; }
        public Nullable<int> Rooms { get; set; }
        public Nullable<decimal> RatePerNight { get; set; }
        public Nullable<int> Adult { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
        public string MealType { get; set; }
        public Nullable<int> MealCount { get; set; }
        public Nullable<decimal> TotalMeal { get; set; }
        public Nullable<decimal> Discount { get; set; }
        public Nullable<decimal> Commission { get; set; }
        public Nullable<decimal> NetAmount { get; set; }
        public Nullable<int> Allotments { get; set; }
    }
}