using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels
{
    

    public class ObjKecamatan
    {
        public bool status { get; set; }
        public bool is_login { get; set; }
        public string msg { get; set; }
        public MdlKecamatan[] data { get; set; }
    }

    public class MdlKecamatan
    {
        public string id { get; set; }
        public string regency_id { get; set; }
        public string name { get; set; }
    }

}
