using RMS_Service.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using RMS_Service.Controllers;

namespace RMS_Service.Areas.SMAM.Controllers
{
    public class MenuController : BaseController
    {
        #region Menu (SMAM_Menu_ST)
        public List<Menu> GetAllMenu()
        {
            db.Configuration.ProxyCreationEnabled = false;
            var resp = db.SMAM_Menu_ST.Select(x => new Menu()
            {
                MenuId = x.MenuId,
                ParentMenuId = x.ParentMenuId,
                MenuType = x.MenuType,
                MenuDescription = x.MenuDescription,
                IconPath = x.IconPath,
                MenuSeq = x.MenuSeq,
                urlPath = x.urlPath,
                DefaultValue = x.DefaultValue,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn,
                RoleName = x.RoleName,
                LocalizeId = x.LocalizeId

            }).ToList();
            return resp;
        }
        public SMAM_Menu_ST GetMenuById(int id)
        {
            var resp = db.SMAM_Menu_ST.Where(x => x.MenuId == id).FirstOrDefault();
            return resp;
        }
        public int InsertMenu(SMAM_Menu_ST menu)
        {
            try
            {
                db.SMAM_Menu_ST.Add(menu);
                db.SaveChanges();
                return menu.MenuId;
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }

        }
        public void UpdateMenu(SMAM_Menu_ST menu)
        {
            try
            {
                db.Entry(menu).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
                //return 0;
            }
        }
        public void DeleteMenu(SMAM_Menu_ST menu, int Code)
        {
            try
            {
                var resq = db.SMAM_Menu_ST.Where(x => x.MenuId == Code).FirstOrDefault();
                if (resq != null)
                {
                    db.Entry(resq).State = EntityState.Deleted;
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
