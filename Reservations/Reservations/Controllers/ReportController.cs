using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Reservations.Models;


namespace Reservations.Controllers
{
    //public class ReportController : Controller
    //{
    //    UserServiceModel dbUser = new UserServiceModel();
    //    Utility utility = new Utility();
    //    UsersClient uclient = new UsersClient();
    //    public ActionResult Index(string saleAccount, string guestName, string hotelName, string refNo)
    //    {
    //        var reportData = GetReservationReport(saleAccount, guestName, hotelName, refNo);
    //        return View(reportData);
    //    }

    //    private List<HotelReservationReportModel> GetReservationReport(string saleAccount, string guestName, string hotelName, string refNo)
    //    {
    //        List<HotelReservationReportModel> reportList = new List<HotelReservationReportModel>();

    //        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
    //        {
    //            using (SqlCommand cmd = new SqlCommand("SP_Get_ReservationDetails_ByFilters", con))
    //            {
    //                cmd.CommandType = CommandType.StoredProcedure;
    //                cmd.Parameters.AddWithValue("@SaleAccount", (object)saleAccount ?? DBNull.Value);
    //                cmd.Parameters.AddWithValue("@FirstName", (object)guestName ?? DBNull.Value);
    //                cmd.Parameters.AddWithValue("@HotelName", (object)hotelName ?? DBNull.Value);
    //                cmd.Parameters.AddWithValue("@RefNo", (object)refNo ?? DBNull.Value);

    //                con.Open();
    //                SqlDataReader rdr = cmd.ExecuteReader();
    //                while (rdr.Read())
    //                {
    //                    reportList.Add(new HotelReservationReportModel
    //                    {
    //                        SaleAccount = rdr["SaleAccount"].ToString(),
    //                        ResDate = Convert.ToDateTime(rdr["ResDate"]),
    //                        RefNo = rdr["RefNo"].ToString(),
    //                        GuestName = rdr["GuestName"].ToString(),
    //                        CheckIn = Convert.ToDateTime(rdr["CheckIn"]),
    //                        CheckOut = Convert.ToDateTime(rdr["CheckOut"]),
    //                        TotalNights = Convert.ToInt32(rdr["TotalNights"]),
    //                        Rooms = Convert.ToInt32(rdr["Rooms"]),
    //                        HotelName = rdr["HotelName"].ToString(),
    //                        HotelView = rdr["HotelView"].ToString(),
    //                        HotelMeal = rdr["HotelMeal"].ToString(),
    //                        RoomType = rdr["RoomType"].ToString(),
    //                        CityName = rdr["CityName"].ToString(),
    //                        RatePerNight = Convert.ToDecimal(rdr["RatePerNight"]),
    //                        TotalAmount = Convert.ToDecimal(rdr["TotalAmount"])
    //                    });
    //                }
    //            }
    //        }

    //        return reportList;
    //    }
    //}
}