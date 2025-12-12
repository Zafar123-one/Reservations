using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Reservations.Models
{
    public class Login
    {
        public string id { get; set; }
        public string password { get; set; }
    }

    public class ChangePassword
    {
        public string id { get; set; }
        public string Oldpassword { get; set; }
        public string Newpassword { get; set; }
    }

    public class ForgotPassword
    {
        public int? UserId { get; set; }
        public string UserName{ get; set; }
    }

    public class Signup
    {
        public string OrganizationName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string OrgType { get; set; }
    }

}