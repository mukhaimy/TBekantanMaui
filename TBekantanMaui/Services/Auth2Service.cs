using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBekantanMaui.WApiModels;

namespace TBekantanMaui.Services
{
    public class Auth2Service : MyBasicHttpService
    {
        public readonly string BaseAddressTest = "http://192.168.77.71:8080/bekantan-api/";

        public async Task<string> GetTest()
        {
            string strResult = await BasicGetStringAsync($"api/v1/auth2/test", BaseAddressTest);            
            return strResult;
        }

        public async Task<ObjRegisterMasyarakatV2> PostRegistrasi(InputRegisterMasyarakatV2 input)
        {
            var json = JsonConvert.SerializeObject(input);
            var stringContent = new StringContent(json, UnicodeEncoding.UTF8, "application/json");
            string jsonResult = await BasicPostStringAsync("api/v1/auth2/registrasi", stringContent, BaseAddressTest);
            ObjRegisterMasyarakatV2 hsl = JsonConvert.DeserializeObject<ObjRegisterMasyarakatV2>(jsonResult);            
            return hsl;
        }

        public async Task<ObjBaseOutput> ResetPasswordMasyarakat(string no_telpon)
        {
            string jsonResult = await BasicPostStringAsync($"api/v1/auth2/new_password_masy?no_telpon={no_telpon}",
                null, BaseAddressTest);
            ObjBaseOutput hsl = JsonConvert.DeserializeObject<ObjBaseOutput>(jsonResult);
            return hsl;
        }


    }
}
