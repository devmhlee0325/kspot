using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KSPOT_WEBAPI.Models
{
    public class ReadModel
    {
        public string lic_key { get; set; }
        public string lic_type_cm { get; set; }
        public string pc_key { get; set; }
        public DateTime active_dt { get; set; }
        public DateTime expire_dt { get; set; }
        public DateTime last_updt_dt { get; set; }
    }
}