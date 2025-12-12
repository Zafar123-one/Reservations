using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
//using WPS.WPSService;

namespace Reservations.Models
{
    public class Common
    {
    }

    public class SMSA_HotelMst_ST
    {
        public int HotelId { get; set; }
        public Nullable<int> OrgID { get; set; }
        public string Organization { get; set; }
        public Nullable<int> CompanyID { get; set; }
        public string CompanyName { get; set; }
        public string Title { get; set; }
        public string HotelName { get; set; }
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
        public Nullable<int> AccountId { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }

        public List<SMSA_HotelRooms_ST> HotelRooms { get; set; }
        public List<SMSA_HotelMeal_ST> HotelMeal { get; set; }
        public List<SMSA_HotelBanks_ST> HotelBanks { get; set; }

    }
    public class SMSA_HotelRooms_ST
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
    public class SMSA_HotelMeal_ST
    {
        public int HMealId { get; set; }
        public Nullable<int> MealTypeId { get; set; }
        public Nullable<decimal> Rate { get; set; }
        public Nullable<bool> Active { get; set; }
        public Nullable<System.DateTime> EffFrom { get; set; }
        public Nullable<System.DateTime> EffTo { get; set; }
        public Nullable<int> HotelId { get; set; }
    }
    public class SMSA_HotelBanks_ST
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
    public class SMSA_Organization_ST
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
      
    public class SMSA_MealType_ST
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

    public class SMSA_HotelViews_ST
    {
        public int HViewId { get; set; }
        public Nullable<int> CompanyId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Company { get; set; }
    }

    public class SMSA_CompanyMst_ST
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
        public Nullable<int> AccountId { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<System.DateTime> ModifyOn { get; set; }
        public Nullable<int> ModifyBy { get; set; }
    }

    public class SMSA_HotelCategory_ST
    {
        public int HCategoryId { get; set; }
        public Nullable<int> CompanyId { get; set; }
        public string Description { get; set; }
        public Nullable<bool> Active { get; set; }
        public string Company { get; set; }

    }

    public class SMSA_RoomType_ST
    {
        public int RoomTypeId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Nullable<int> MaxPerson { get; set; }
        public Nullable<bool> Active { get; set; }
    }
    public class SMSA_Seasons_ST
    {
        public int SeasonId { get; set; }
        public string SeasonName { get; set; }
    }
    public class SMSA_Bank_ST
    {
        public int BankId { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string RoutingCode { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
    }
    public class SMSA_Country_ST
    {
        public int CountryID { get; set; }
        public string Title { get; set; }
        public string CountryName { get; set; }
        public string CountryCode { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
    }
    public class SMSA_City_ST
    {
        public int CityID { get; set; }
        public string Title { get; set; }
        public string CityName { get; set; }
        public string Country { get; set; }
        public Nullable<int> CountryID { get; set; }
        public Nullable<int> CreateBy { get; set; }
        public Nullable<System.DateTime> CreateOn { get; set; }
    }
    public class SRCC_SalesAccount_ST
    {
        public int SaleAccId { get; set; }
        public string SaleAccount { get; set; }
        public string AccountType { get; set; }
        public Nullable<int> ParentSaleId { get; set; }
        public Nullable<int> OrgId { get; set; }
        public string Organization { get; set; }
        public Nullable<int> CompanyId { get; set; }
        public string CompanyName { get; set; }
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
        public Nullable<int> AccountId { get; set; }

        public string Bank { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
    }
    public class SMSA_Nationality_St
    {
        public int NationalityId { get; set; }
        public string Nationality { get; set; }
    }

    public partial class SMSA_VisitorType_ST
    {
        public int VisitorTypeId { get; set; }
        public string VisitorTypeName { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
    }

    public partial class SMSA_VehicleType_ST
    {
        public int VehicleTypeId { get; set; }
        public string VehicleTypeName { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
    }

    public partial class SMSA_Visitor_ST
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

    public partial class FNGL_HeadAccounts_FirstLevel
    {
        public string AccountCode { get; set; }
        public string AccountName { get; set; }
        public Nullable<int> childnodecount { get; set; }
    }

    public partial class FNGL_HeadAccounts_ST
    {
        public long ChartOfAccountID { get; set; }
        public string AccountCode { get; set; }
        public string GroupAct { get; set; }
        public string AccountName { get; set; }
        public string AccountType { get; set; }
        public string AccountLevel { get; set; }
        public Nullable<decimal> AccountNature { get; set; }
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
        public string AccountLevelFirst { get; set; }

    }

    public class SMSA_HotelAllotmentMst_TR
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
        public List<SMSA_HotelAllotmentDtl_TR> AllotmentDtl { get; set; }

    }

    public class SMSA_HotelAllotmentDtl_TR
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
    public class AllotementHotel
    {
        public int AllotmentId { get; set; }
        public Nullable<int> HotelId { get; set; }
        public string HotelName { get; set; }
    }

    public partial class Rpt_Invoice_Reservation_Result
    {
        public Nullable<System.DateTime> ResDate { get; set; }
        public string ResType { get; set; }
        public Nullable<System.DateTime> TentativeOn { get; set; }
        public string TentativeBy { get; set; }
        public string RegistarNo { get; set; }
        public string ResBy { get; set; }
        public int SaleAccId { get; set; }
        public string SaleAccount { get; set; }
        public string Email { get; set; }
        public string CompanyName { get; set; }
        public string OrgName { get; set; }
        public string Name { get; set; }
        public string RefNo { get; set; }
        public string NatioNality { get; set; }
        public string ContactNo { get; set; }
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
        public Nullable<int> Allotments { get; set; }
        public Nullable<int> MealCount { get; set; }
        public Nullable<decimal> TotalMeal { get; set; }
        public Nullable<decimal> Discount { get; set; }
        public Nullable<decimal> Commission { get; set; }
        public Nullable<decimal> NetAmount { get; set; }
        public string MP { get; set; }
        public string NTS { get; set; }
        public string Bank_Name { get; set; }
        public string Acc_No { get; set; }
        public string IBN_No { get; set; }
        public string Account_Name { get; set; }
        public string Swift_Code { get; set; }
    }
    
    public class SMSA_ReservationMst_TR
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
        public List<SMSA_ReservationDtl_TR> ReservationDtl { get; set; }
        public double TotalAmount { get; set; }
    }
    public class SMSA_ReservationDtl_TR
    {
        public int ResDtlId { get; set; }
        public Nullable<int> ResId { get; set; }
        public string Source { get; set; }
        public Nullable<int> AllotmentId { get; set; }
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
    }

    public class SMSA_Booking_HIS
    {
        public int BookingId { get; set; }
        public Nullable<int> ResId { get; set; }
        public Nullable<System.DateTime> ConfirmedOn { get; set; }
        public Nullable<int> ConfirmedBy { get; set; }        

    }

    public class SMSA_Booking_HI
    {
        public int BookingId { get; set; }
        public Nullable<int> ResId { get; set; }
        public Nullable<System.DateTime> ConfirmedOn { get; set; }
        public Nullable<int> ConfirmedBy { get; set; }
        public List<V_RESERVATIONS_TR> V_RESERVATIONS_TR { get; set; }

    }

    public class FNGL_Accounts_ST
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
        public string AccountType { get; set; }
    }

    public class FNGL_SubAccounts_ST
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

    public class FNGL_ControlAccounts_ST
    {
        public int ControlAccountId { get; set; }
        public Nullable<int> MainAccountId { get; set; }
        public string MainActName { get; set; }
        public string AccountName { get; set; }
        
    }

    public class FNGL_MainAccounts_ST
    {
        public int MainAccountId { get; set; }
        public Nullable<int> ControlAccountId { get; set; }
        public string AccountCode { get; set; }
        public string GroupAct { get; set; }
        public string AccountName { get; set; }
        public Nullable<decimal> ActLevelDigit { get; set; }
        public string ControlAccountName { get; set; }
        public string AccountType { get; set; }
    }

    public class V_RESERVATIONS_TR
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
        public Nullable<bool> Active { get; set; }
    }
    //Add Report View//
    public class ReservationReportModel
    {
        public string SaleAccount { get; set; }
        public DateTime ResDate { get; set; }
        public string RefNo { get; set; }
        public string GuestName { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public int TotalNights { get; set; }
        public int Rooms { get; set; }
        public string HotelName { get; set; }
        public string HotelView { get; set; }
        public string HotelMeal { get; set; }
        public string RoomType { get; set; }
        public string CityName { get; set; }
        public decimal RatePerNight { get; set; }
        public decimal TotalAmount { get; set; }
    }
}