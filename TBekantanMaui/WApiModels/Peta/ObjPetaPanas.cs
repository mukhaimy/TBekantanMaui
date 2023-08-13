using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels.Peta
{
   // http://bekantan.kalsel.polri.go.id/bekantan-api/api/v1/peta_api/petaApi
   // parameter :
   //   provinsi
   //   tanggal_awal
   //   tanggal_akhir

   public class ObjPetaPanas
   {
      public bool status { get; set; }
      public int status_code { get; set; }
      public MdlPetaPanas[] data { get; set; }
   }

   public class MdlPetaPanas
   {
      public int id { get; set; }
      public int id_user { get; set; }
      public string jenis_laporan { get; set; }
      public string pelapor { get; set; }
      public string judul_laporan { get; set; }
      public string keterangan { get; set; }
      public string foto { get; set; }
      public double lat { get; set; }
      public double lng { get; set; }
      public string date { get; set; }
      public string time { get; set; }
      public int tingkat_percaya { get; set; }
      public string satelit { get; set; }
      public string kecamatan { get; set; }
      public string kabupaten { get; set; }
      public string provinsi { get; set; }
      public string nama_file { get; set; }
      public string keterangan_tindak_lanjut { get; set; } = string.Empty;
      public long? status_tindak_lanjut { get; set; }
      public string foto_tindak_lanjut { get; set; } = string.Empty;
      public long? id_user_tindak { get; set; }
      public long? status_notif { get; set; }
      public string created_at { get; set; }
      public string updated_at { get; set; }
      public double radius_kemungkinan { get; set; }
      public string tipe { get; set; }
      public long? is_api { get; set; }
      public long? id_old { get; set; }
      public long? status_send_mabes { get; set; }


   }

}
