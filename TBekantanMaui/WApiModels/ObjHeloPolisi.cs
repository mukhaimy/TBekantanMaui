using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels
{
    public class ObjHeloPolisi
    {
        public bool status { get; set; }
        public int status_code { get; set; }
        public MdlHeloPolisi[] data { get; set; }

    }

    public class MdlHeloPolisi
    {
        public int id { get; set; }
        // public int id_kantor { get; set; }
        public string nama { get; set; }
        public string telp { get; set; }
        // public string created_at { get; set; }
        // public string updated_at { get; set; }
    }
}
