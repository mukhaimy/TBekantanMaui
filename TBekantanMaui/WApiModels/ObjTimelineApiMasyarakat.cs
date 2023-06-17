using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels
{
    public class InpTimelineApiMasyarakat
    {
        public int id_user { get; set; }
        public int? id_kota { get; set; }
        public int? index { get; set; }
    }

    public class ObjTimelineApiMasyarakat
    {
        public bool status { get; set; }
        public int status_code { get; set; }
        public int total_data { get; set; }
        public MdlTimelineApiMasyarakat[] data { get; set; }
        public string msg { get; set; }
    }

    public class MdlTimelineApiMasyarakat
    {
        public int id { get; set; }
        public int id_user { get; set; }
        public int id_kegiatan { get; set; }
        public int id_jenis_kegiatan { get; set; }
        public string keterangan { get; set; }
        public string foto { get; set; }
        public float lat { get; set; }
        public float lng { get; set; }
        public string keterangan_tindak_lanjut { get; set; }
        public int status_tindak_lanjut { get; set; }
        public int id_user_tindak { get; set; }
        public string foto_tindak_lanjut { get; set; }
        public string waktu_tindak_lanjut { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
        public object id_hospot_lapan { get; set; }
        public object id_hotspot_lapan { get; set; }
        public string alamat_lokasi { get; set; }
        public string kota_lokasi { get; set; }
        public int id_polres { get; set; }
        public object patroli { get; set; }
        public object alat_pendukung { get; set; }
        public object file_laporan { get; set; }
        public object objek { get; set; }
        public object kegiatan { get; set; }
        public object waktu_kegiatan { get; set; }
        public object tempat { get; set; }
        public object status_send_mabes { get; set; }
        public string kategori_kegiatan { get; set; }
        public string jenis_kegiatan { get; set; }
        public string nama { get; set; }
        public int id_level { get; set; }
    }

}
