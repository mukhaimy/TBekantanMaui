using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels
{

    //public class ObjKategoriKegiatan
    //{
    //    public MdlKategoriKegiatan[] data { get; set; }
    //}

    //public class MdlKategoriKegiatan
    //{
    //    public int id { get; set; }
    //    public string kategori_kegiatan { get; set; }
    //}

    //public class Rootobject
    //{
    //    public Class1[] Property1 { get; set; }
    //}

    public class MdlKategoriKegiatan
    {
        public int id { get; set; }
        public string kategori_kegiatan { get; set; }

        public static List<MdlKategoriKegiatan> BasicsetNonRepresif()
        {
            List<MdlKategoriKegiatan> hsl = new List<MdlKategoriKegiatan>();
            hsl.Add(new MdlKategoriKegiatan() { id = 2, kategori_kegiatan = "Laporan Pencegahan" });
            // hsl.Add(new MdlKategoriKegiatan() { id = 3, kategori_kegiatan = "Represif" });
            hsl.Add(new MdlKategoriKegiatan() { id = 6, kategori_kegiatan = "Lapor Titik Api" });
            hsl.Add(new MdlKategoriKegiatan() { id = 7, kategori_kegiatan = "Lapor Bukan Titik Api" });

            return hsl;
        }
    }

}
