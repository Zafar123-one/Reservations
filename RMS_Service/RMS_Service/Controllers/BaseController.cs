using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using RMS_Service.Models;

namespace RMS_Service.Controllers
{
    public class BaseController : ApiController
    {
        // GET: Base
        public RVSEntities db = new RVSEntities();
    }
}