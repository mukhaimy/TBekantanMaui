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
            var json = JsonConvert.SerializeObject(inputSaveKegiatan);
            var stringContent = new StringContent(json, UnicodeEncoding.UTF8, "application/json");
            // use MediaTypeNames.Application.Json in Core 3.0+ and Standard 2.1+

            // var httpContent = new StringContent("{ " + baseContent + " }", Encoding.UTF8, "application/json");
            string jsonResult = await BasicPostStringAsync("api/v1/lapor/saveKegiatan", stringContent);
            ObjSaveKegiatan hsl = JsonConvert.DeserializeObject<ObjSaveKegiatan>(jsonResult);
            return hsl;
        }

        // karena format sama
        public static async Task<ObjSaveKegiatan> PostPenandaanBpk(InputPenadaanBpk inputPenadaanBpk)
        {
            var json = JsonConvert.SerializeObject(inputPenadaanBpk);
            var stringContent = new StringContent(json, UnicodeEncoding.UTF8, "application/json");

            string jsonResult = await BasicPostStringAsync("api/v1/lapor/savePenandaanBPK", stringContent);
            ObjSaveKegiatan hsl = JsonConvert.DeserializeObject<ObjSaveKegiatan>(jsonResult);
            return hsl;
        }

        // karena format sama
        public static async Task<ObjSaveKegiatan> PostPenandaanRukan(InputPenadaanBpk input1)
        {
            var json = JsonConvert.SerializeObject(input1);
            var stringContent = new StringContent(json, UnicodeEncoding.UTF8, "application/json");

            string jsonResult = await BasicPostStringAsync("api/v1/lapor/savePenandaanRukan", stringContent);
            ObjSaveKegiatan hsl = JsonConvert.DeserializeObject<ObjSaveKegiatan>(jsonResult);
            return hsl;
        }


        public static async Task<ObjSaveKegiatan> PostLaporanTambangIlegal(InputTambangIlegal inputTambangIlegal)
        {
            var json = JsonConvert.SerializeObject(inputTambangIlegal);
            var stringContent = new StringContent(json, UnicodeEncoding.UTF8, "application/json");
            // use MediaTypeNames.Application.Json in Core 3.0+ and Standard 2.1+

            // var httpContent = new StringContent("{ " + baseContent + " }", Encoding.UTF8, "application/json");
            string jsonResult = await BasicPostStringAsync("api/v1/lapor/saveLaporanTambangIlegal", stringContent);
            ObjSaveKegiatan hsl = JsonConvert.DeserializeObject<ObjSaveKegiatan>(jsonResult);
            return hsl;
        }

    }
}
