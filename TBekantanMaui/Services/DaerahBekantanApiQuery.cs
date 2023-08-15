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

        // http://bekantan.kalsel.polri.go.id/bekantan-api/api/v1/get_kabupaten?province_id=63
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

        // http://192.168.77.71:8080/bekantan-api/api/v1/get_kecamatan?regency_id=6371
        public async Task<MdlKecamatan[]> GetKecamatan(string regency_id)
        {
            string jsonResult = await BasicGetStringAsync($"api/v1/get_kecamatan?regency_id={regency_id}");
            ObjKecamatan hsl = JsonConvert.DeserializeObject<ObjKecamatan>(jsonResult);
            if (hsl.status)
            {
                return hsl.data;
            }
            return null;
        }

        // http://192.168.77.71:8080/bekantan-api/api/v1/get_kelurahan?district_id=6371010
        public async Task<MdlKelurahan[]> GetKelurahan(string district_id)
        {
            string jsonResult = await BasicGetStringAsync($"api/v1/get_kelurahan?district_id={district_id}");
            ObjKelurahan hsl = JsonConvert.DeserializeObject<ObjKelurahan>(jsonResult);
            if (hsl.status)
            {
                return hsl.data;
            }
            return null;
        }
    }
}
