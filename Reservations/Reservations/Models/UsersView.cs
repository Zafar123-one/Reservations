using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;

namespace Reservations.Models
{
    public class UsersView
    {
        //public string _BaseURL = "http://localhost:53975/api/";
        public string _BaseURL = System.Configuration.ConfigurationManager.AppSettings["RMSUrl"].ToString();
        public HttpClient client = new HttpClient();
    }
}