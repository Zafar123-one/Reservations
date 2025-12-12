using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace Reservations.Areas.SMSA.Controllers
{
    public class VisitorController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/Visitor    
        public ActionResult VisitorIndex()
        {

            try
            {
                string url = "smsa/Visitor/GetAllVisitor";
                List<SMSA_Visitor_ST> Visitor = uclient.GetEntityList<SMSA_Visitor_ST>(url);
                return View(Visitor);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Visitor Views Setup Api/smsa/Visitor/GetAllVisitor", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }


        }
        [HttpGet]
        public ActionResult Visitor(decimal Code)
        {
            string url = "smsa/VisitorType/GetAllVisitorType";
            List<SMSA_VisitorType_ST> VisitorType = uclient.GetEntityList<SMSA_VisitorType_ST>(url);
            ViewBag.VisitorTypeId = new SelectList(VisitorType, "VisitorTypeId", "VisitorTypeName");

            url = "smsa/VehicleType/GetAllVehicleType";
            List<SMSA_VehicleType_ST> VehicleType = uclient.GetEntityList<SMSA_VehicleType_ST>(url);
            ViewBag.VehicleTypeId = new SelectList(VehicleType, "VehicleTypeId", "VehicleTypeName");

            if (Code > 0)
            {
                url = "smsa/Visitor/GetVisitorById/";
                SMSA_Visitor_ST Visitor = uclient.GetEntityById<SMSA_Visitor_ST>(url, Code);
                Visitor.IsAdult = ((Visitor.IsAdult == null) || (Visitor.IsAdult == false)) ? false : true;
                ViewBag.VisitorTypeId = new SelectList(VisitorType, "VisitorTypeId", "VisitorTypeName", Visitor.VisitorTypeId);
                ViewBag.VehicleTypeId = new SelectList(VehicleType, "VehicleTypeId", "VehicleTypeName", Visitor.VehicleTypeId);
                return View(Visitor);
            }
            return View();
        }
        [HttpPost]
        public ActionResult Visitor(SMSA_Visitor_ST Visitor)
        {

            bool result = false; string strMessage = "";
            try
            {
                if (Visitor.VisitorId > 0)// Edit
                {
                    string url = "smsa/Visitor/UpdateVisitor/" + Visitor.VisitorId;
                    uclient.InsertEntity(url, Visitor);
                    result = true; strMessage = "Visitor successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {
                    string url = "smsa/Visitor/InsertVisitor";
                    uclient.InsertEntity(url, Visitor);
                    result = true; strMessage = "Visitor successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Visitor Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteVisitor(decimal Code)
        {
            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("smsa/Visitor/DeleteVisitor/?Code=" + Code);
                result = true; strMessage = "Visitor successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "Visitor Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
    }
}
