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

        public static async Task<ObjPesanUntukPetugas> PostPesanUntukPetugas()
        {
            string jsonResult = await BasicPostStringAsync("api/v1/lapor/getPesan", null);
            ObjPesanUntukPetugas hsl = JsonConvert.DeserializeObject<ObjPesanUntukPetugas>(jsonResult);
            return hsl;
        }

        // TimelineApiMasyarakat
        public static async Task<ObjTimelineApiMasyarakat> PostTimelineApiMasyarakat(int id_user, int? id_kota, int? page = null)
        {
            string baseContent = "\"id_user\": \"" + id_user.ToString() + "\"";
            if (id_kota != null)
            {
                baseContent += ", \"id_kota\": \"" + id_kota.Value.ToString() + "\"";
            }
            if (page != null)
            {
                baseContent += ", \"index\": \"" + page.Value.ToString() + "\"";
            }
            var httpContent = new StringContent("{ " + baseContent + " }", Encoding.UTF8, "application/json");

            string jsonResult = await BasicPostStringAsync("api/v1/getTimelineApiMasyarakat", httpContent);
            ObjTimelineApiMasyarakat hsl = JsonConvert.DeserializeObject<ObjTimelineApiMasyarakat>(jsonResult);
            return hsl;
        }
    }
}
