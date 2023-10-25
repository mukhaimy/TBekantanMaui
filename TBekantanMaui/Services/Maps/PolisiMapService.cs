using Mapsui;
using Mapsui.Extensions;
using Mapsui.Layers;
using Mapsui.Projections;
using Mapsui.Styles;
using Newtonsoft.Json;
using Syncfusion.Maui.DataSource.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBekantanMaui.WApiModels;
using TBekantanMaui.WApiModels.Peta;

namespace TBekantanMaui.Services.Maps
{
    public class PolisiMapService : MyBasicHttpService
    {

        public async Task<MdlPetaKantorPolres[]> PostPetaKantorPolres()
        {
            string jsonResult = await BasicGetStringAsync($"api/v1/get_kantor");// stringContent); // httpContent); // null); 
            MdlPetaKantorPolres[] hsl = JsonConvert.DeserializeObject<MdlPetaKantorPolres[]>(jsonResult);
            return hsl;
        }

        public async Task<Dictionary<int, string>> GetKodePolres()
        {
            MdlPetaKantorPolres[] list1 = await PostPetaKantorPolres();
            var l2 = list1.Where(x => x.jenis_kantor == "POLRES").Select(x => new { x.id, x.nama_kantor });
            Dictionary<int, string> hsl = new Dictionary<int, string>();
            l2.ForEach(x => hsl.Add(x.id, x.nama_kantor));
            return hsl;
        }

        public async Task<MdlPetaKantorPolsek[]> PostPetaKantorPolsek(int id_kantor)
        {
            string jsonResult = await BasicGetStringAsync($"api/v1/get_polsek?id_kantor={id_kantor}");
            MdlPetaKantorPolsek[] hsl = JsonConvert.DeserializeObject<MdlPetaKantorPolsek[]>(jsonResult);
            return hsl;
        }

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

        public async Task<IEnumerable<IFeature>> KantorPolres_MakeFeature()
        {
            
            var obj1 = await PostPetaKantorPolres();

            var redPinStyle = SymbolStyles.CreatePinStyle(pinColor: Mapsui.Styles.Color.Red, symbolScale: 0.7);
            var greenPinStyle = SymbolStyles.CreatePinStyle(pinColor: Mapsui.Styles.Color.Green, symbolScale: 0.7);

            List<IFeature> hsl = new List<IFeature>();
            foreach (var x in obj1)
            {
                var feature = new PointFeature(SphericalMercator.FromLonLat(x.longt_kantor, x.lat_kantor).ToMPoint());
                feature["Pimpinan"] = x.nama_kepala + " / " + x.nrp_kepala;
                feature["Telpon"] = x.no_telpon;
                feature["Alamat"] = x.alamat;
                feature["Lintang"] = x.lat_kantor;
                feature["Bujur"] = x.longt_kantor;

                if (x.jenis_kantor == "POLDA")
                {
                    feature.Styles = new List<IStyle>
                    {
                        redPinStyle,
                        CreateCalloutStyle(x.nama_kantor, feature.ToStringOfKeyValuePairs())

                    };
                }
                else
                {
                    feature.Styles = new List<IStyle>
                    {
                        greenPinStyle,
                        CreateCalloutStyle(x.nama_kantor, feature.ToStringOfKeyValuePairs())

                    };
                }

                hsl.Add(feature);
            }
            return hsl;
        }

        public async Task<IEnumerable<IFeature>> KantorPolsek_MakeFeature(int id_kantor)
        {

            var greenPinStyle = SymbolStyles.CreatePinStyle(pinColor: Mapsui.Styles.Color.DarkGreen, symbolScale: 0.7);
            var yellowPinStyle = SymbolStyles.CreatePinStyle(pinColor: Mapsui.Styles.Color.YellowGreen, symbolScale: 0.7);
            List<IFeature> hsl = new List<IFeature>();

            var obj0 = await PostPetaKantorPolres();
            var obj0Main = obj0.FirstOrDefault(x => x.id == id_kantor);
            if (obj0Main != null)
            {
                var feature = new PointFeature(SphericalMercator.FromLonLat(obj0Main.longt_kantor, obj0Main.lat_kantor).ToMPoint());
                feature["Pimpinan"] = obj0Main.nama_kepala + " / " + obj0Main.nrp_kepala;
                feature["Telpon"] = obj0Main.no_telpon;
                feature["Alamat"] = obj0Main.alamat;
                feature["Lintang"] = obj0Main.lat_kantor;
                feature["Bujur"] = obj0Main.longt_kantor;

                feature.Styles = new List<IStyle>
                {
                    greenPinStyle,
                    CreateCalloutStyle(obj0Main.nama_kantor, feature.ToStringOfKeyValuePairs())
                };
                hsl.Add(feature);
            }


            var obj1 = await PostPetaKantorPolsek(id_kantor);

            
            foreach (var x in obj1)
            {
                var feature = new PointFeature(SphericalMercator.FromLonLat(x.longt_kantor, x.lat_kantor).ToMPoint());
                feature["Pimpinan"] = x.nama_kapolsek + " / " + x.nrp_kapolsek;
                feature["Telpon"] = x.no_telpon;
                feature["Alamat"] = x.alamat;
                feature["Lintang"] = obj0Main.lat_kantor;
                feature["Bujur"] = obj0Main.longt_kantor;

                feature.Styles = new List<IStyle>
                {
                    yellowPinStyle,
                    CreateCalloutStyle(x.nama_polsek, feature.ToStringOfKeyValuePairs())

                };

                hsl.Add(feature);
            }
            return hsl;
        }


    }


}
