using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBekantanMaui.WApiModels;

namespace TBekantanMaui.Services
{
    public class CuacaBmkgApiQuery 
    {

        private static string _baseAddress = GlobalValue.MainApiAddress;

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

        public static async Task<List<DatumBmkgCuaca>> GetCuacaBmkg()
        {            
            string jsonResult = await BasicGetStringAsync("api/v1/getCuacaBmkg");
            if(string.IsNullOrEmpty(jsonResult))
            {
                return new List<DatumBmkgCuaca>();
            }
            else
            {
                var hslData = JsonConvert.DeserializeObject<BekantanCuacaBmkg>(jsonResult);
                return hslData.data.ToList();
            }            
        }


        //public async Task<List<DatumBmkgCuaca>> GetCuacaBmkg()
        //{
        //    string jsonResult = await BasicGetStringAsync($"api/v1/getCuacaBmkg");
        //    BekantanCuacaBmkg hsl = JsonConvert.DeserializeObject<BekantanCuacaBmkg>(jsonResult);
        //    if (hsl.status == "success")
        //    {
        //        return hsl.data.ToList();
        //    }
        //    return [];
        //}
    }
}
