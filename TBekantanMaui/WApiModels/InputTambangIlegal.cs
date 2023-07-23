using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels
{
    public class InputTambangIlegal
    {
        public long id_user { get; set; }
        public string judul { get; set; }
        public string deskripsi { get; set; }
        public string tempat_kejadian { get; set; }
        public string dugaan_palaku { get; set; }
        public string modus_operandi { get; set; }
        public string jumlah_alat_luas_area { get; set; }

        public string foto { get; set; }
        public double lat { get; set; }
        public double lng { get; set; }
        public string alamat { get; set; }
    }
}
