using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels
{

    public class ObjTelponPenting
    {
        public bool status { get; set; }
        public int status_code { get; set; }
        public MdlTelponPenting[] data { get; set; }
    }

    public class MdlTelponPenting
    {
        public int id { get; set; }
        //public int id_kota { get; set; }
        public string nama { get; set; }
        public string telp { get; set; }
        //public string created_at { get; set; }
        //public string updated_at { get; set; }
    }

    
}
