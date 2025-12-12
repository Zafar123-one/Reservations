using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Reservations.Models;
using Reservations.UserServiceClass;

namespace Reservations.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        UserServiceModel dbUser = new UserServiceModel();
        UsersClient client = new UsersClient();
        Utility utility = new Utility();
        #region Login
        public ActionResult Login()
        {
            Utility utility = new Utility();

            #region Admin
            if (Membership.GetUser("admin") == null)
            {
                MembershipCreateStatus status;
                // Generate a new 12-character password with 1 non-alphanumeric character.
                //y0t(9ci&xUn^
                string password = utility.GetUniqueKey(8);//Membership.GeneratePassword(8, 0);
                                                          // string password = "123456";

                SMIM_UserMst_ST userentity = new SMIM_UserMst_ST();

                userentity.UserName = "admin";
                userentity.UserTypeId = 1;//db.HRMS_UserType_ST.Where(x => x.Description == "Admin").Select(x => x.UserTypeId).FirstOrDefault();
                userentity.FirstName = "admin";
                userentity.LastName = "admin";
                userentity.Email = "irfanrafiq90@gmail.com";
                userentity.CreateOn = System.DateTime.Now;
                userentity.CreatedBy = 0;
                dbUser.InsertUser(userentity);
                MembershipUser newUser = Membership.CreateUser("admin", password, "admin", "ok", "ok", true, out status);
                //utility.sendMail("irfanrafiq90@gmail.com", "Admin Credential", "Admin User created successfully<br/> Password is " + password);


            }
            #endregion
            return View();
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Abandon();
            Session.Clear();
            Session["url"] = null;

            Session["timer"] = null;

            return RedirectToAction("Login", "Login");
        }

        [HttpPost]
        public ActionResult Verification(Login tt)
        {
            if (Request.UrlReferrer == null || Request.UrlReferrer.Segments[Request.UrlReferrer.Segments.Length - 1] == "")
                return RedirectToAction("Login", "Login");

            try
            {
                MvcHtmlString urlEncrypt;
                string dashboard = "";
                string sUserName = tt.id, sPassword = tt.password;

                if (!Membership.ValidateUser(sUserName, sPassword))
                {
                    return Json(new { success = false, response = "Invalid User & Password." });
                }
                else
                {
                    FormsAuthentication.SetAuthCookie(sUserName, true);

                    Session["UserInfo"] = sUserName;

                    var respUserDetail = dbUser.GetUserByUserName(sUserName);// db.HRMS_UserMst_ST.Include(c => c.HRMS_UserType_ST).Where(a => a.UserName == sUserName).FirstOrDefault();
                    var respUserTypeDetail = dbUser.getUserTypebyId(respUserDetail.UserTypeId.Value);// db.HRMS_UserType_ST.Where(x => x.UserTypeId == respUserDetail.UserTypeId).FirstOrDefault();

                    if (respUserTypeDetail.Type == "A")
                    {
                        if (respUserDetail.LoginDate == null)
                        {
                            urlEncrypt = Encrypted.EncodedAction(null, "ChangePassword", "Login", "", new { user = respUserDetail.UserId.ToString(), OrgId = respUserDetail.OrgId == null ? 0 : respUserDetail.OrgId, CompanyId = respUserDetail.CompanyId == null ? 0 : respUserDetail.CompanyId }, null);
                            dashboard = urlEncrypt.ToString();
                        }
                        else
                        {
                            urlEncrypt = Encrypted.EncodedAction(null, "Dashboard", "Home", "", new { user = respUserDetail.UserId.ToString(), OrgId = 0, CompanyId = 0 }, null);
                            dashboard = urlEncrypt.ToString();

                            Session["uid"] = respUserDetail.UserId;
                            Session["url"] = dashboard;
                        }
                    }

                    else
                    {
                        if (respUserDetail.LoginDate == null)
                        {
                            urlEncrypt = Encrypted.EncodedAction(null, "ChangePassword", "Login", "", new { user = respUserDetail.UserId.ToString(), OrgId = respUserDetail.OrgId == null ? 0 : respUserDetail.OrgId, CompanyId = respUserDetail.CompanyId == null ? 0 : respUserDetail.CompanyId }, null);
                            dashboard = urlEncrypt.ToString();
                        }
                        else
                        {
                            urlEncrypt = Encrypted.EncodedAction(null, "Dashboard", "Home", "", new { user = respUserDetail.UserId.ToString(), OrgId = respUserDetail.OrgId == null ? 0 : respUserDetail.OrgId, CompanyId = respUserDetail.CompanyId == null ? 0 : respUserDetail.CompanyId }, null);
                            dashboard = urlEncrypt.ToString();

                            Session["url"] = dashboard;
                        }
                    }

                }
                return Json(new { success = true, response = dashboard });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, response = ex.Message });
            }

        }
        #endregion

        #region Change Password
        public ActionResult ChangePassword(int? user)
        {
            if (Request.UrlReferrer == null || Request.UrlReferrer.Segments[Request.UrlReferrer.Segments.Length - 1] == "")
                return RedirectToAction("Login", "Login");

            return View();
        }

        [HttpPost]
        [Decrypted]
        public ActionResult ChangePassword(int? user, int? OrgId, int? CompanyId, ChangePassword tt)
        {
            MembershipUser mu = Membership.GetUser(Session["UserInfo"].ToString());
            string pass = mu.GetPassword("ok");
            string myUrl = "/Login";

            if (tt.Newpassword.Length < 6)
            {
                return Json(new { success = false, response = "Password must be minimum 6 characters." });
            }

            if (pass == tt.Oldpassword)
            {
                if (mu.ChangePassword(pass, tt.Newpassword))
                {
                    var reqLogin = dbUser.GetUserById(user.Value);//db.HRMS_UserMst_ST.Include(c => c.HRMS_UserType_ST).Where(x => x.UserId == user).FirstOrDefault();
                    if (reqLogin.LoginDate == null)
                    {
                        reqLogin.LoginDate = DateTime.Now;
                        dbUser.UpdateUser(reqLogin);
                    }

                    return Json(new { success = true, response = myUrl });
                }
                return Json(new { success = false, response = "Password change failed. Please contact your administrator." });
            }

            return Json(new { success = false, response = "Old password is incorrect." });


        }
        #endregion

        #region Forgot Passowrd
        [Decrypted]


        public ActionResult ForgotPassword(int? user)
        {
            if (Request.UrlReferrer == null || Request.UrlReferrer.Segments[Request.UrlReferrer.Segments.Length - 1] == "")
                return RedirectToAction("Login", "Login");

            return View();
        }

        [HttpPost]
        public ActionResult ForgotPassword(ForgotPassword tt)
        {
            try
            {
                if (Request.UrlReferrer == null || Request.UrlReferrer.Segments[Request.UrlReferrer.Segments.Length - 1] == "")
                    return RedirectToAction("Login", "Login");

                string body = string.Empty;
                string Username = "";
                string Password = "";

                MembershipUser mu = Membership.GetUser(tt.UserName);

                //GetIPAddress();
                if (mu != null)
                {
                    if (mu.UserName != null || mu.UserName != string.Empty)
                    {
                        Password = mu.GetPassword("ok");
                        Username = tt.UserName;

                        //using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailFormat/ForgotPassword.html")))
                        //{
                        //    body = reader.ReadToEnd();

                        //}
                        //string Email = dbUser.GetUserByUserName(tt.UserName).Email;//db.HRMS_UserMst_ST.Where(x => x.UserName == tt.Username).Select(x => x.Email).FirstOrDefault();

                        //body = body.Replace("{Username}", tt.UserName);
                        //body = body.Replace("{Password}", Password);

                        //utility.sendMail(Email, "Forgot Password", body);

                        string strMessage = "Password has been successfully. Password is " + Password + "";

                        return Json(new { success = true, response = strMessage });
                    }
                    else
                    {
                        return Json(new { success = false, response = "Username is invalid." });
                    }
                }
                else
                {
                    return Json(new { success = false, response = "Username is invalid." });
                }

            }
            catch (Exception ex)
            {
                Log.LogWrite("Forgot Password Faild : " + ex.Message, "Forgot Password Failed", ex);
                return Json(new { success = false, response = "Forgot password failed. Please contact your administrator." });
                throw;
            }

        }
        #endregion

        #region Signup

        public ActionResult Signup()
        {
            return View();
        }

        [Decrypted]
        [HttpPost]
        public ActionResult Signup(Signup tt)
        {
            try
            {
                bool result = false;
                string strMessage = "";
                if (tt.UserName != "" && tt.OrganizationName != "" && tt.Email != "")
                {
                    if (Membership.GetUser(tt.UserName) == null)
                    {
                        #region Organization Creation
                        int userid = dbUser.GetUserByUserName("Admin").UserId;
                        string compUserName = tt.UserName;
                        int intmaxcount = 0;
                        SMSA_Organization_ST organization = new SMSA_Organization_ST();
                        organization.UserName = tt.OrgType == "S" ? "Org" + tt.UserName : tt.UserName;
                        organization.Title = tt.OrganizationName;
                        organization.CreatedBy = userid;
                        organization.CreatedOn = DateTime.Now;
                        organization.Status = "P";
                        organization.Reference = "Online Portal";
                        string url = "smsa/Organization/InsertOrganization/";
                        client.InsertEntity(url, organization);

                        #endregion

                        #region User Creation and Organization registration with approval
                        MembershipCreateStatus status;

                        // Generate a new 12-character password with 1 non-alphanumeric character.
                        string password = utility.GetUniqueKey(8);//Membership.GeneratePassword(8, 0);
                        UserServiceClass.SMIM_UserMst_ST user = new SMIM_UserMst_ST();
                        utility.IsSpecifed(user);
                        user.FirstName = tt.FirstName;
                        user.LastName = tt.LastName;
                        user.Email = tt.Email;
                        user.UserTypeId = dbUser.getUserTypes().Where(x => x.Type == "O").Select(x => x.UserTypeId).FirstOrDefault();
                        user.CreateOn = System.DateTime.Now;
                        user.CreatedBy = userid;
                        user.UserName = tt.UserName;
                        user.OrgId = 2;
                        if (tt.OrgType == "S")
                            user.UserName = "Org" + tt.UserName;

                        dbUser.InsertUser(user);
                        MembershipUser newUser = Membership.CreateUser(user.UserName, password, tt.UserName, "ok", "ok", true, out status);

                       
                        #endregion

                        string body = string.Empty;
                        using (StreamReader reader = new StreamReader(Server.MapPath("~/emailer/SignupEmail.html")))
                        {
                            body = reader.ReadToEnd();

                        }

                        body = body.Replace("{Name}", tt.OrganizationName);

                        var request = System.Web.HttpContext.Current.Request;
                        //MvcHtmlString urlEncrypt = Encrypted.EncodedActionLink(null, "Click Here", "AccountActivation", request.Url.Authority + "/Login", new { Organization = tt.HRMS_Organization_ST.OrgID, UserName = compUserName, Package = tt.HRMS_Organization_ST.HRPkgId }, null);
                        //utility.sendMail(tt.Email, "Account Activation", "You have successfully registered.Login credentials are given below : <br/> User Name : " + compUserName + "<br/> Password  :" + password + "<br/> " + urlEncrypt + " to activate your account. Thank You. ");
                        utility.sendMail(tt.Email, "Awaiting For approval", body);

                        result = true;
                        strMessage = "Organization successfully registered. Please wait your request is under process, you will receive an email with credentials soon. Thank You.";
                        return Json(new { success = result, response = strMessage });
                    }
                    else
                    {
                        return Json(new { success = false, response = "User Name already exists" });
                    }
                }
                else
                {
                    return Json(new { success = false, response = "Please fill all fields" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, response = ex.Message.ToString() });
            }
        }

        public bool CheckUser(string sUserName)
        {
            if (Membership.GetUser(sUserName) != null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public ActionResult Successful()
        {
            return View();
        }
        #endregion

    }
}