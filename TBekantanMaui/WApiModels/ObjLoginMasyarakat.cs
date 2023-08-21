using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels
{

    public class ObjLoginMasyarakat
    {
        public bool status { get; set; }
        public bool is_login { get; set; }
        public string msg { get; set; }
        public MdlfLoginMasyarakat data { get; set; }
        public string access_token { get; set; }
        public long access_token_exp { get; set; }
    }

    public class MdlfLoginMasyarakat
    {
        public long id { get; set; }
        public string username { get; set; }
        public string nrp_admin { get; set; }
        public string call_sign { get; set; }
        public string password { get; set; }
        public long? id_level { get; set; }
        public long? id_level_op { get; set; }
        public long? id_unit { get; set; }
        public long? id_provinsi { get; set; }
        public long? id_kota { get; set; }
        public long? id_kantor { get; set; }
        public long? id_polsek { get; set; }
        public long? id_district { get; set; }
        public string id_village { get; set; }
        public string no_telpon { get; set; }
        public string no_identitas { get; set; }
        public string nama { get; set; }
        public string alamat { get; set; }
        public string email { get; set; }
        public string tempat_lahir { get; set; }
        public string tgl_lahir { get; set; }
        public string agama { get; set; }
        public string pekerjaan { get; set; }
        public string foto { get; set; }
        public string status { get; set; }
        public string satker { get; set; }
        public string ktp { get; set; }
        public string jenis_kelamin { get; set; }
        public string bpjs { get; set; }
        public string gol_darah { get; set; }
        public string rhesus_darah { get; set; }
        public string user_key { get; set; }
        public string user_token { get; set; }
        public string remember_token { get; set; }
        public string pangkat { get; set; }
        public string jabatan { get; set; }
        public string device_id { get; set; }
        public string firebase_id { get; set; }
        public string ktp_prov_id { get; set; }
        public string ktp_prov_name { get; set; }
        public string ktp_kota_id { get; set; }
        public string ktp_kota_name { get; set; }
        public string ktp_kec_id { get; set; }
        public string ktp_kec_name { get; set; }
        public string ktp_kel_id { get; set; }
        public string ktp_kel_name { get; set; }
        public string ktp_alamat { get; set; }
        public string ktp_pendidikan_akhir { get; set; }
        public string ktp_nama_lengkap_ayah { get; set; }
        public string ktp_nik_ibu { get; set; }
        public string ktp_gol_darah { get; set; }
        public string ktp_no_akta_kwn { get; set; }
        public string ktp_tgl_kwn { get; set; }
        public string ktp_no_akta_lhr { get; set; }
        public string ktp_nik_ayah { get; set; }
        public string ktp_tgl_cerai { get; set; }
        public string ktp_status_kawin { get; set; }
        public string ktp_no_akta_cerai { get; set; }
        public string ktp_stat_hbkel { get; set; }
        public string ktp_ektp_status { get; set; }
        public string ktp_ektp_created { get; set; }
        public string ktp_no_kk { get; set; }
        public string ktp_nama_lengkap_ibu { get; set; }
        public string app_version { get; set; }
        public string _token_reset_password { get; set; }
        public string _token_reset_expired { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
        public string access_token { get; set; }
        public string access_token_exp { get; set; }
    }
}
