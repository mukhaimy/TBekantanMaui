using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.Services
{
    public class PetaBekantanApiQuery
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

    }
}
