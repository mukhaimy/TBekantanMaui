using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels
{
    
    public class ObjPesanUntukPetugas
    {
        public bool status { get; set; }
        public int status_code { get; set; }
        public MdlPesanUntukPetugas[] data { get; set; }
    }

    // Pola yang sama dengan pesan untuk Masyarakat
    public class MdlPesanUntukPetugas
    {
        public int id { get; set; }
        public int? id_kantor { get; set; }
        public int? id_kantor_pengirim { get; set; }
        public int? id_level { get; set; }
        public int? id_unit { get; set; }
        public int? id_user { get; set; }
        public string judul { get; set; }
        public string detail { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
    }

}
