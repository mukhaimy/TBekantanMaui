using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels
{
    
    //public class ObjJenisKegiatan
    //{
    //    public MdlJenisKegiatan[] data { get; set; }
    //}

    public class MdlJenisKegiatan
    {
        public int id { get; set; }
        public int id_kegiatan { get; set; }
        public string jenis_kegiatan { get; set; }

        public static List<MdlJenisKegiatan> BasicsetLaporPencegahan()
        {
            List<MdlJenisKegiatan> hsl = new List<MdlJenisKegiatan>();
            hsl.Add(new MdlJenisKegiatan() { id = 1, id_kegiatan = 2, jenis_kegiatan = "Patroli" });
            hsl.Add(new MdlJenisKegiatan() { id = 2, id_kegiatan = 2, jenis_kegiatan = "Sosialisasi" });
            hsl.Add(new MdlJenisKegiatan() { id = 3, id_kegiatan = 2, jenis_kegiatan = "Koordinasi" });
            hsl.Add(new MdlJenisKegiatan() { id = 4, id_kegiatan = 2, jenis_kegiatan = "Bangun Kanal / Embung" });
            hsl.Add(new MdlJenisKegiatan() { id = 5, id_kegiatan = 2, jenis_kegiatan = "Bangun Menara Pantau" });
            hsl.Add(new MdlJenisKegiatan() { id = 6, id_kegiatan = 2, jenis_kegiatan = "Inovasi Lainnya" });

            return hsl;
        }
    }

}
