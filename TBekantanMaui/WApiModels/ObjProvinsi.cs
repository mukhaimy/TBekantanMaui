using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels
{

    public class ObjProvinsi
    {
        public bool status { get; set; }
        public bool is_login { get; set; }
        public string msg { get; set; }
        public MdlProvinsi[] data { get; set; }
    }

    public class MdlProvinsi
    {
        public string id { get; set; }
        public string name { get; set; }
    }

}
