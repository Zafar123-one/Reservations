using Reservations.Controllers;
using Reservations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Reservations.Areas.SMSA.Controllers
{
    public class SeasonsController : Controller
    {
        CommonController commonCon = new CommonController();
        UsersClient uclient = new UsersClient();
        // GET: SMSA/SeasonsType    
        public ActionResult SeasonsIndex()
        {

            try
            {
                string url = "smsa/Seasons/GetAllSeasons";
                List<SMSA_Seasons_ST> Seasons = uclient.GetEntityList<SMSA_Seasons_ST>(url);
                return View(Seasons);
            }

            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Seasons Setup Api/smsa/Seasons/GetAllSeasonsIndex", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }


        }
        [HttpGet]
        public ActionResult Seasons(decimal Code)
        {

            if (Code > 0)
            {

                string url = "smsa/Seasons/GetSeasonsById/";

                SMSA_Seasons_ST Seasons = uclient.GetEntityById<SMSA_Seasons_ST>(url, Code);
                return View(Seasons);
            }
            return View();
        }
        [HttpPost]
        public ActionResult Seasons(SMSA_Seasons_ST Seasons)
        {

            bool result = false; string strMessage = "";
            try
            {
                if (Seasons.SeasonId > 0)// Edit
                {
                    string url = "smsa/Seasons/UpdateSeasons/" + Seasons.SeasonId;
                    uclient.InsertEntity(url, Seasons);
                    result = true; strMessage = "Seasons successfully updated.";
                    return Json(new { success = result, response = strMessage });
                }
                else
                {
                    string url = "smsa/Seasons/InsertSeasons";
                    uclient.InsertEntity(url, Seasons);
                    result = true; strMessage = "Seasons successfully saved.";
                    return Json(new { success = result, response = strMessage });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite(ex.Message, "Seasons Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
        [HttpPost]
        public ActionResult DeleteSeasons(decimal Code)
        {


            bool result = false; string strMessage = "";
            try
            {
                uclient.DeleteEntity("smsa/Seasons/DeleteSeasons/?Code=" + Code);
                result = true; strMessage = "Seasons successfully delete.";
                return Json(new { success = true, response = strMessage });
            }
            catch (Exception ex)
            {

                Log.LogWrite(ex.Message, "Seasons Insert/Update/Delete", ex);
                return Json(new { success = false, response = "Access denied. Please contact your administrator." });
            }
        }
    }
}
