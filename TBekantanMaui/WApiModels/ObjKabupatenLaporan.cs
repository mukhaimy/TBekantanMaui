using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels
{
    
    public class ObjKabupatenLaporan
    {
        public bool status { get; set; }
        public bool is_login { get; set; }
        public string msg { get; set; }
        public MdlKabupatenLaporan[] data { get; set; }
    }

    public class MdlKabupatenLaporan
    {
        public string id { get; set; }
        public string province_id { get; set; }
        public string name { get; set; }
        public int urutan { get; set; }
    }

}
