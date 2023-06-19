using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBekantanMaui.WApiModels;

namespace TBekantanMaui.Services
{
    public class LaporKegiatanApiQuery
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

        public static async Task<ObjSaveKegiatan> PostSaveKegiatan(InputSaveKegiatan inputSaveKegiatan)
        {
            //string baseContent = "\"id_user\": \"" + inputSaveKegiatan.id_user.ToString() + "\"";
            //baseContent += "\"id_kegiatan\": \"" + inputSaveKegiatan.id_kegiatan.ToString() + "\"";
            //baseContent += "\"id_jenis_kegiatan\": \"" + inputSaveKegiatan.id_jenis_kegiatan.ToString() + "\"";
            //baseContent += "\"keterangan\": \"" + inputSaveKegiatan.keterangan + "\"";
            //baseContent += "\"lat\": \"" + inputSaveKegiatan.lat.ToString().Replace(',', '.') + "\"";
            //baseContent += "\"lng\": \"" + inputSaveKegiatan.lng.ToString().Replace(',', '.') + "\"";
            //baseContent += "\"alamat\": \"" + inputSaveKegiatan.alamat + "\"";
            //baseContent += "\"foto\": \"" + inputSaveKegiatan.foto + "\"";

            var json = JsonConvert.SerializeObject(inputSaveKegiatan);
            var stringContent = new StringContent(json, UnicodeEncoding.UTF8, "application/json"); 
            // use MediaTypeNames.Application.Json in Core 3.0+ and Standard 2.1+

            // var httpContent = new StringContent("{ " + baseContent + " }", Encoding.UTF8, "application/json");
            string jsonResult = await BasicPostStringAsync("api/v1/lapor/saveKegiatan", stringContent);
            ObjSaveKegiatan hsl = JsonConvert.DeserializeObject<ObjSaveKegiatan>(jsonResult);
            return hsl;
        }
    }
}
