using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels
{
    
    public class ObjKelurahan
    {
        public bool status { get; set; }
        public bool is_login { get; set; }
        public string msg { get; set; }
        public MdlKelurahan[] data { get; set; }
    }

    public class MdlKelurahan
    {
        public string id { get; set; }
        public string district_id { get; set; }
        public string name { get; set; }
    }

}
