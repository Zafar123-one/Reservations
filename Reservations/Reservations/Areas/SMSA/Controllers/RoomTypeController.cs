using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Reservations.Areas.SMSA.Controllers
{
    public class RoomTypeController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/RoomType    
        public ActionResult RoomTypeIndex()
        {

            try
            {
                string url = "smsa/RoomType/GetAllRoomType";
                List<SMSA_RoomType_ST> RoomType = uclient.GetEntityList<SMSA_RoomType_ST>(url);
                return View(RoomType);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Hotel Views Setup Api/smsa/RoomType/GetAllRoomTypeIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }


        }
        [HttpGet]
        public ActionResult RoomType(decimal Code)
        {
            if (Code > 0)
            {
                string url = "smsa/RoomType/GetRoomTypeById/";
                SMSA_RoomType_ST RoomType = uclient.GetEntityById<SMSA_RoomType_ST>(url, Code);
                RoomType.Active = ((RoomType.Active == null) || (RoomType.Active == false)) ? false : true;
                return View(RoomType);
            }
            return View();
        }
        [HttpPost]
        public ActionResult RoomType(SMSA_RoomType_ST RoomType)
        {
            bool result = false; string strMessage = "";
            try
            {
                RoomType.Active = ((RoomType.Active == null) || (RoomType.Active == false)) ? false : true;

                if (RoomType.RoomTypeId > 0)// Edit
                {
                    string url = "smsa/RoomType/UpdateRoomType/" + RoomType.RoomTypeId;
                    uclient.InsertEntity(url, RoomType);
                    result = true; strMessage = "RoomType successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {
                    string url = "smsa/RoomType/InsertRoomType";
                    uclient.InsertEntity(url, RoomType);
                    result = true; strMessage = "RoomType successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "RoomType Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteRoomType(decimal Code)
        {


            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("smsa/RoomType/DeleteRoomType/?Code=" + Code);
                result = true; strMessage = "RoomType successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "RoomType Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
    }
}
