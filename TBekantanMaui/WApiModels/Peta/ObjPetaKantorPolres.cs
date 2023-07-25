using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels.Peta
{
    
    public class ObjPetaKantorPolres
    {
        public MdlPetaKantorPolres[] Property1 { get; set; }
    }

    public class MdlPetaKantorPolres
    {
        public int id { get; set; }
        public string jenis_kantor { get; set; }
        public string nama_kantor { get; set; }
        public string nama_kota { get; set; }
        public string foto_kantor { get; set; }
        public string alamat { get; set; }
        public string nrp_kepala { get; set; }
        public string nama_kepala { get; set; }
        public string pangkat_kepala { get; set; }
        public string foto_kepala { get; set; }
        public string no_telpon { get; set; }
        public string email { get; set; }
        public float lat_kantor { get; set; }
        public float longt_kantor { get; set; }
        public int id_kantor { get; set; }
        public int id_polda { get; set; }
        public int id_regencies { get; set; }
        public string level { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
    }

}
