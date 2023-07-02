using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels.Peta
{
    

    public class ObjPetaKantorNonpolisi
    {
        public bool status { get; set; }
        public MdlKantorBhabin[] bhabin { get; set; }
        public MdlKantorBpk[] onbpk { get; set; }
        public MdlKantorManggala[] manggala { get; set; }
        public MdlKantorPospol[] pospol { get; set; }
        public MdlKantorTni[] tni { get; set; }
        // public string[] lainnya { get; set; }
        public string data { get; set; }
    }

    public class MdlKantorBhabin
    {
        public int id { get; set; }
        public string nrp { get; set; }
        public string nama_personil { get; set; }
        public string pangkat { get; set; }
        public int id_kantor { get; set; }
        public int id_polsek { get; set; }
        public int province_id { get; set; }
        public int regency_id { get; set; }
        public int district_id { get; set; }
        public string village_id { get; set; }
        public string alamat { get; set; }
        public string foto { get; set; }
        public  double lat { get; set; }
        public  double lng { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
        public string name { get; set; }
        public string nama_kantor { get; set; }
        public string nama_polsek { get; set; }
    }

    public class MdlKantorBpk
    {
        public int id { get; set; }
        public string regency_id { get; set; }
        public string nama_bpk { get; set; }
        public string nomor_telp { get; set; }
        public  double lat { get; set; }
        public  double lng { get; set; }
        public string alamat { get; set; }
        public string foto { get; set; }
        public string penanggung_jawab { get; set; }
        public int? id_user { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
    }

    public class MdlKantorManggala
    {
        public int id { get; set; }
        public int id_jenis_titik { get; set; }
        public int id_kantor { get; set; }
        public string id_kota { get; set; }
        public  double lat { get; set; }
        public  double lon { get; set; }
        public string alamat { get; set; }
        public string nama_titik { get; set; }
        public string keterangan { get; set; }
        public string penanggung_jawab { get; set; }
        public string foto { get; set; }
        public string nomor_telp { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
    }

    public class MdlKantorPospol
    {
        public int id { get; set; }
        public int id_jenis_titik { get; set; }
        public int id_kantor { get; set; }
        public string id_kota { get; set; }
        public  double lat { get; set; }
        public  double lon { get; set; }
        public string alamat { get; set; }
        public string nama_titik { get; set; }
        public string keterangan { get; set; }
        public string penanggung_jawab { get; set; }
        public string foto { get; set; }
        public string nomor_telp { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
    }

    public class MdlKantorTni
    {
        public int id { get; set; }
        public int id_jenis_titik { get; set; }
        public int id_kantor { get; set; }
        public string id_kota { get; set; }
        public  double lat { get; set; }
        public  double lon { get; set; }
        public string alamat { get; set; }
        public string nama_titik { get; set; }
        public string keterangan { get; set; }
        public string penanggung_jawab { get; set; }
        public string foto { get; set; }
        public string nomor_telp { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
    }

}
