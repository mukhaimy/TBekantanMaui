using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.Services
{
    public class MyBasicHttpService
    {
        public readonly string BaseAddress = "http://bekantan.kalsel.polri.go.id/bekantan-api/";

        public async Task<string> BasicPostStringAsync(string path, HttpContent obj_parameter)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(BaseAddress);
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

        public async Task<string> BasicPostStringAsync(string path, HttpContent obj_parameter, string baseAddress2)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseAddress2);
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

        public async Task<string> BasicGetStringAsync(string path)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(BaseAddress);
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

        public async Task<string> BasicGetStringAsync(string path, string baseAddress2)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseAddress2);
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
