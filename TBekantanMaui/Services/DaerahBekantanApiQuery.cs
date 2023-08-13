using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBekantanMaui.WApiModels;
using TBekantanMaui.WApiModels.Peta;

namespace TBekantanMaui.Services
{
    public class DaerahBekantanApiQuery : MyBasicHttpService
    {
        public async Task<MdlProvinsi[]> GetProvinsi()
        {
            string jsonResult = await BasicGetStringAsync($"api/v1/get_provinsi");
            ObjProvinsi hsl = JsonConvert.DeserializeObject<ObjProvinsi>(jsonResult);
            if (hsl.status)
            {
                return hsl.data;
            }
            return null;
        }

        // http://bekantan.kalsel.polri.go.id/bekantan-api/api/v1/get_kabupaten?province_id=11
        public async Task<MdlKabupaten[]> GetKabupaten(string province_id)
        {
            string jsonResult = await BasicGetStringAsync($"api/v1/get_kabupaten?province_id={province_id}");
            ObjKabupaten hsl = JsonConvert.DeserializeObject<ObjKabupaten>(jsonResult);
            if (hsl.status)
            {
                return hsl.data;
            }
            return null;
        }
    }
}
