using Mapsui;
using Mapsui.Extensions;
using Mapsui.Layers;
using Mapsui.Projections;
using Mapsui.Styles;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBekantanMaui.WApiModels.Peta;

namespace TBekantanMaui.Services.Maps
{
    public class KegiatanService : MyBasicHttpService
    {

        public async Task<ObjPetaKegiatan> PostPetaKegiatan(int idJenisKegiatan, DateTime d0, DateTime d1)
        {
            //GlobalValue.MainApiAddress;/api/v1/peta/peta_kegiatan?dataKegiatan=[4]&tanggal_awal=1&tanggal_akhir=1&tanggal_awal_keg=2020-06-14&tanggal_akhir_keg=2023-05-20
            string queryStr = "api/v1/peta/peta_kegiatan?dataKegiatan=[" + idJenisKegiatan.ToString() +
                "]&tanggal_awal=1&tanggal_akhir=1&tanggal_awal_keg=" + d0.ToString("yyyy-MM-dd") +
                "&tanggal_akhir_keg=" + d1.ToString("yyyy-MM-dd") ;

            string jsonResult = await BasicPostStringAsync(queryStr, null);// stringContent); // httpContent); // null); 
            ObjPetaKegiatan hsl = JsonConvert.DeserializeObject<ObjPetaKegiatan>(jsonResult);
            return hsl;
        }

        // title = jenis_kegiatan
        private CalloutStyle CreateCalloutStyle(string title, string content) // (string title, string subtitle)
        {
            return new CalloutStyle
            {
                Title = title,
                TitleFont = { FontFamily = null, Size = 14, Italic = false, Bold = true },
                TitleFontColor = Mapsui.Styles.Color.Black,

                Subtitle = content,
                SubtitleFont = { FontFamily = null, Size = 13, Italic = false, Bold = false },
                SubtitleFontColor = Mapsui.Styles.Color.DarkGray,

                Type = CalloutType.Detail,
                MaxWidth = 220,
                RectRadius = 10,
                ShadowWidth = 4,
                Enabled = false,
                SymbolOffset = new Offset(0, SymbolStyle.DefaultHeight * 1f)
            };
        }

        public async Task<IEnumerable<IFeature>> Kegiatan_MakeFeature(int idJenisKegiatan, DateTime d0, DateTime d1)
        {
            var obj1 = await PostPetaKegiatan(idJenisKegiatan, d0, d1);
            MdlPetaKegiatan[] tArray = obj1.data;

            List<IFeature> hsl = new List<IFeature>();
            foreach (var x in tArray)
            {
                if (x.lng != null && x.lat != null)
                {
                    var feature = new PointFeature(SphericalMercator.FromLonLat(x.lng.Value, x.lat.Value).ToMPoint());
                    feature["Keterangan"] = x.keterangan;
                    feature["Alamat"] = x.alamat_lokasi;
                    // feature["Koordinat"] = x.lat.ToString() + " ; " + x.lng.ToString();
                    feature["Lintang"] = x.lat;
                    feature["Bujur"] = x.lng;
                    feature["Person"] = x.nama;

                    feature.Styles = new List<IStyle>
                    {
                    // CreateBitmapStyle(bitmapId, bitmapHeight),                    
                    CreateCalloutStyle(x.created_at + " | " +  x.jenis_kegiatan, feature.ToStringOfKeyValuePairs())
                    };
                    hsl.Add(feature);
                }
            }
            return hsl;
        }

    }
}
