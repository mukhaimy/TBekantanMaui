using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels
{
    public class InputSaveKegiatan
    {
        public long id_user { get; set; }
        public int id_kegiatan { get; set; }
        public int id_jenis_kegiatan { get; set; }
        public string keterangan { get; set; }
        public string foto { get; set; }
        public double lat { get; set; }
        public double lng { get; set; }
        public string alamat { get; set; }
    }
}
