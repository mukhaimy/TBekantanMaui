using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels.Peta
{
    
    public class ObjPetaKantorPolsek
    {
        public MdlPetaKantorPolsek[] Property1 { get; set; }
    }

    public class MdlPetaKantorPolsek
    {
        public int id { get; set; }
        public int id_kantor { get; set; }
        public string nama_polsek { get; set; }
        public string foto_polsek { get; set; }
        public string alamat { get; set; }
        public string nrp_kapolsek { get; set; }
        public string pangkat_kapolsek { get; set; }
        public string nama_kapolsek { get; set; }
        public string foto_kapolsek { get; set; }
        public string no_telpon { get; set; }
        public string email { get; set; }
        public float lat_kantor { get; set; }
        public float longt_kantor { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
    }

}
