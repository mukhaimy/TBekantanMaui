using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels
{
    public class BekantanCuacaBmkg
    {
        public string status { get; set; }
        public string server_time { get; set; }
        public int total_wilayah { get; set; }
        public DatumBmkgCuaca[] data { get; set; }
    }

    public class DatumBmkgCuaca
    {
        public string kabupaten_kota { get; set; }
        public string kecamatan { get; set; }
        public string desa { get; set; }
        public string kode_adm4 { get; set; }
        public string kode_kabkota { get; set; }
        public string waktu { get; set; }
        public string kode_cuaca { get; set; }
        public string deskripsi { get; set; }
        public string suhu { get; set; }
        public string kelembapan_persen { get; set; }
        public string angin { get; set; }
        public string jarak_pandang { get; set; }

        public DateTime realWaktu
        {
            get
            {
                DateTime.TryParse(waktu, out DateTime dt);
                return dt;
            }
        }
    }

}
