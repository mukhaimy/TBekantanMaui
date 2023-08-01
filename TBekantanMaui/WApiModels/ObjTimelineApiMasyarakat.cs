using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels
{
    // Class ini serupa dengan TimelineApiPetugas

    public class InpTimelineApiMasyarakat
    {
        public int id_user { get; set; }
        public int? id_kota { get; set; }
        public long? index { get; set; }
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
        public long id { get; set; }
        public long id_user { get; set; }
        public long id_kegiatan { get; set; }
        public long id_jenis_kegiatan { get; set; }
        public string keterangan { get; set; }
        public string foto { get; set; }
        public double? lat { get; set; }
        public double? lng { get; set; }
        public string keterangan_tindak_lanjut { get; set; }
        public long status_tindak_lanjut { get; set; }
        public long id_user_tindak { get; set; }
        public string foto_tindak_lanjut { get; set; }
        public string waktu_tindak_lanjut { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
        public string id_hospot_lapan { get; set; }
        public string id_hotspot_lapan { get; set; }
        public string alamat_lokasi { get; set; }
        public string kota_lokasi { get; set; }
        public long id_polres { get; set; }
        public string patroli { get; set; }
        public string alat_pendukung { get; set; }
        public string file_laporan { get; set; }
        public string objek { get; set; }
        public string kegiatan { get; set; }
        public string waktu_kegiatan { get; set; }
        public string tempat { get; set; }
        public string status_send_mabes { get; set; }
        public string kategori_kegiatan { get; set; }
        public string jenis_kegiatan { get; set; }
        public string nama { get; set; }
        public long id_level { get; set; }
        public string tindakan { get; set; }
        public Color tindakan_warna { get; set; }
    }

}
