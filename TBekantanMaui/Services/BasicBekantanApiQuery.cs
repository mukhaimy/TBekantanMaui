using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBekantanMaui.WApiModels;

namespace TBekantanMaui.Services
{
    public class BasicBekantanApiQuery
    {
        private static string _baseAddress = "http://bekantan.kalsel.polri.go.id/bekantan-api/";
        
        private static async Task<string> BasicPostStringAsync(string path, HttpContent obj_parameter)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(_baseAddress);
                var responseTask = client.PostAsync(path, obj_parameter);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = await result.Content.ReadAsStringAsync();
                    return readTask; 
                }
            }
            return string.Empty;
        }

        private static async Task<string> BasicGetStringAsync(string path)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(_baseAddress);
                var responseTask = client.GetAsync(path);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = await result.Content.ReadAsStringAsync();
                    return readTask;
                }
            }
            return string.Empty;
        }

        #region Telpon Penting
        public static async Task<ObjHeloPolisi> PostHeloPolisi()
        {
            string jsonResult = await BasicPostStringAsync("api/v1/getHaloPolisi", null);
            ObjHeloPolisi hsl = JsonConvert.DeserializeObject<ObjHeloPolisi>(jsonResult);
            return hsl;
        }

        public static async Task<ObjTelponPenting> PostTelponPenting()
        {
            string jsonResult = await BasicPostStringAsync("api/v1/getTelpPenting", null);
            ObjTelponPenting hsl = JsonConvert.DeserializeObject<ObjTelponPenting>(jsonResult);
            return hsl;
        }

        #endregion

        public static async Task<ObjPesanUntukPetugas> PostPesanUntukPetugas()
        {
            string jsonResult = await BasicPostStringAsync("api/v1/lapor/getPesan", null);
            ObjPesanUntukPetugas hsl = JsonConvert.DeserializeObject<ObjPesanUntukPetugas>(jsonResult);
            return hsl;
        }

        // model data pesan untuk masyarakat sama dengan pesan untuk petugas
        public static async Task<ObjPesanUntukPetugas> PostPesanUntukMasyarakat()
        {
            string jsonResult = await BasicPostStringAsync("api/v1/lapor/getPesanMasyarakat", null);
            ObjPesanUntukPetugas hsl = JsonConvert.DeserializeObject<ObjPesanUntukPetugas>(jsonResult);
            return hsl;
        }


        #region Timeline / Laporan

        // http://bekantan.kalsel.polri.go.id/bekantan-api/api/v1/get_kabupaten?province_id=63
        public static async Task<ObjKabupatenLaporan> GetKabupetenInKalsel(int province_id = 63)
        {
            // string baseContent = "\"province_id\": \"" + province_id.ToString() + "\"";            
            // var httpContent = new StringContent("{ " + baseContent + " }", Encoding.UTF8, "application/json");

            string jsonResult = await BasicGetStringAsync($"api/v1/get_kabupaten?province_id={province_id}");
            ObjKabupatenLaporan hsl = JsonConvert.DeserializeObject<ObjKabupatenLaporan>(jsonResult);
            return hsl;
        }


        // TimelineApiMasyarakat
        public static async Task<ObjTimelineApiMasyarakat> PostTimelineApiMasyarakat(long id_user, int? id_kota, long? index = null)
        {
            string baseContent = "\"id_user\": \"" + id_user.ToString() + "\"";
            if (id_kota != null)
            {
                baseContent += ", \"id_kota\": \"" + id_kota.Value.ToString() + "\"";
            }
            if (index != null)
            {
                baseContent += ", \"index\": \"" + index.Value.ToString() + "\"";
            }
            var httpContent = new StringContent("{ " + baseContent + " }", Encoding.UTF8, "application/json");

            string jsonResult = await BasicPostStringAsync("api/v1/getTimelineApiMasyarakat", httpContent);
            ObjTimelineApiMasyarakat hsl = JsonConvert.DeserializeObject<ObjTimelineApiMasyarakat>(jsonResult);
            return hsl;
        }


        // TimelineApipetugas -- dengan model yang sama dengan TimelineApiMasyarakat
        public static async Task<ObjTimelineApiMasyarakat> PostTimelineApiPetugas(long id_user, int? id_kota, long? index = null)
        {
            string baseContent = "\"id_user\": \"" + id_user.ToString() + "\"";
            if (id_kota != null)
            {
                baseContent += ", \"id_kota\": \"" + id_kota.Value.ToString() + "\"";
            }
            if (index != null)
            {
                baseContent += ", \"index\": \"" + index.Value.ToString() + "\"";
            }
            var httpContent = new StringContent("{ " + baseContent + " }", Encoding.UTF8, "application/json");

            string jsonResult = await BasicPostStringAsync("api/v1/getTimelineApiPetugas", httpContent);
            // baris di atas disesuaikan dengan kode getTimelineApiPetugas

            ObjTimelineApiMasyarakat hsl = JsonConvert.DeserializeObject<ObjTimelineApiMasyarakat>(jsonResult);
            return hsl;
        }

        #endregion

        #region Kegiatan
        // api/v1/lapor/kategoriKegiatan
        public static async Task<MdlKategoriKegiatan[]> PostKategoriKegiatan()
        {
            string jsonResult = await BasicPostStringAsync("api/v1/lapor/kategoriKegiatan", null);
            MdlKategoriKegiatan[] hsl = JsonConvert.DeserializeObject<MdlKategoriKegiatan[]>(jsonResult);
            return hsl;
        }

        // http://bekantan.kalsel.polri.go.id/bekantan-api/api/v1/lapor/jenisKegiatan?id_kegiatan=6
        public static async Task<MdlJenisKegiatan[]> PostJenisKegiatan(string id_kegiatan)
        {
            string baseContent = "\"id_kegiatan\": \"" + id_kegiatan + "\"";
            var httpContent = new StringContent("{ " + baseContent + " }", Encoding.UTF8, "application/json");

            string jsonResult = await BasicPostStringAsync("api/v1/lapor/jenisKegiatan", httpContent);
            MdlJenisKegiatan[] hsl = JsonConvert.DeserializeObject<MdlJenisKegiatan[]>(jsonResult);
            return hsl;
        }

        #endregion

        #region Login
        // TimelineApiMasyarakat
        public static async Task<string> PostDeviceId(string username)
        {
            string baseContent = "\"uname\": \"" + username + "\"";            
            var httpContent = new StringContent("{ " + baseContent + " }", Encoding.UTF8, "application/json");
            string jsonResult = await BasicPostStringAsync("api/v1/deviceid", httpContent);
            // ObjTimelineApiMasyarakat hsl = JsonConvert.DeserializeObject<ObjTimelineApiMasyarakat>(jsonResult);
            return jsonResult;
        }

        public static async Task<ObjLoginPetugas> PostLoginPetugas(string username, string password)
        {
            string device_id = await PostDeviceId(username);

            string baseContent = "\"no_telpon\": \"" + username + "\"";
            baseContent += ", \"password\": \"" + password + "\"";
            baseContent += ", \"device_id\": \"" + device_id + "\"";
            var httpContent = new StringContent("{ " + baseContent + " }", Encoding.UTF8, "application/json");

            string jsonResult = await BasicPostStringAsync("api/v1/checkLoginPetugas", httpContent);
            ObjLoginPetugas hsl = JsonConvert.DeserializeObject<ObjLoginPetugas>(jsonResult);
            return hsl;
        }

      public static async Task<ObjLoginMasyarakat> PostLoginMasyarakat(string username, string password)
      {
         string device_id = await PostDeviceId(username);

         string baseContent = "\"no_telpon\": \"" + username + "\"";
         baseContent += ", \"password\": \"" + password + "\"";
         baseContent += ", \"device_id\": \"" + device_id + "\"";
         var httpContent = new StringContent("{ " + baseContent + " }", Encoding.UTF8, "application/json");

         string jsonResult = await BasicPostStringAsync("api/v1/checkLogin", httpContent);        
         ObjLoginMasyarakat hsl = JsonConvert.DeserializeObject<ObjLoginMasyarakat>(jsonResult);
         return hsl;
      }


      #endregion

   }
}
