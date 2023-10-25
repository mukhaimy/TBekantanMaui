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
using TBekantanMaui.WApiModels;
using TBekantanMaui.WApiModels.Peta;

namespace TBekantanMaui.Services.Maps
{
    public class KantorService : MyBasicHttpService
    {

        public async Task<ObjPetaKantorNonpolisi> PostPetaKantorNonpolisi(string namaLembaga)
        {
            // string baseContent = "\"dataKantor\": [ \"" + namaLembaga + "\" ]";
            // var httpContent = new StringContent("{ " + baseContent + " }", Encoding.UTF8, "application/json");

            //InputPetaKantor input1 = new InputPetaKantor(namaLembaga);
            //var json = JsonConvert.SerializeObject(input1);
            //var stringContent = new StringContent(json, UnicodeEncoding.UTF8, "application/json");
            //// string jsonResult = await BasicPostStringAsync("api/v1/lapor/savePenandaanBPK", stringContent);

            string jsonResult = await BasicPostStringAsync($"api/v1/peta/peta_kantor?dataKantor=[\"{namaLembaga}\"]", null);// stringContent); // httpContent); // null); 
            ObjPetaKantorNonpolisi hsl = JsonConvert.DeserializeObject<ObjPetaKantorNonpolisi>(jsonResult);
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

        public async Task<IEnumerable<IFeature>> KantorTni_MakeFeature()
        {
            var obj1 = await PostPetaKantorNonpolisi("tni");
            MdlKantorTni[] tniArray = obj1.tni;

            List<IFeature> hsl = new List<IFeature>();
            foreach (var x in tniArray)
            {
                var feature = new PointFeature(SphericalMercator.FromLonLat(x.lon, x.lat).ToMPoint());
                //feature["Koordinat"] = x.lat.ToString() + " ; " + x.lon.ToString();
                feature["Lintang"] = x.lat;
                feature["Bujur"] = x.lon;
                feature["Alamat"] = x.alamat;
                feature["Telpon"] = x.nomor_telp;
                feature["Penanggung Jawab"] = x.penanggung_jawab;
                feature["Keterangan"] = x.keterangan;

                feature.Styles = new List<IStyle>
                {
                    // CreateBitmapStyle(bitmapId, bitmapHeight),                    
                    CreateCalloutStyle(x.nama_titik, feature.ToStringOfKeyValuePairs())

                };
                hsl.Add(feature);
            }
            return hsl;
        }

        public async Task<IEnumerable<IFeature>> KantorPospol_MakeFeature()
        {
            var obj1 = await PostPetaKantorNonpolisi("pospol");
            MdlKantorPospol[] xArray = obj1.pospol;

            List<IFeature> hsl = new List<IFeature>();
            foreach (var x in xArray)
            {
                var feature = new PointFeature(SphericalMercator.FromLonLat(x.lon, x.lat).ToMPoint());
                // feature["Koordinat"] = x.lat.ToString() + " ; " + x.lon.ToString();
                feature["Lintang"] = x.lat;
                feature["Bujur"] = x.lon;
                feature["Alamat"] = x.alamat;
                feature["Telpon"] = x.nomor_telp;
                feature["Penanggung Jawab"] = x.penanggung_jawab;
                feature["Keterangan"] = x.keterangan;

                feature.Styles = new List<IStyle>
                {
                    // CreateBitmapStyle(bitmapId, bitmapHeight),                    
                    CreateCalloutStyle(x.nama_titik, feature.ToStringOfKeyValuePairs())

                };
                hsl.Add(feature);
            }
            return hsl;
        }

        public async Task<IEnumerable<IFeature>> ManggalaAgni_MakeFeature()
        {
            var obj1 = await PostPetaKantorNonpolisi("manggala");
            MdlKantorManggala[] xArray = obj1.manggala;

            List<IFeature> hsl = new List<IFeature>();
            foreach (var x in xArray)
            {
                var feature = new PointFeature(SphericalMercator.FromLonLat(x.lon, x.lat).ToMPoint());
                // feature["Koordinat"] = x.lat.ToString() + " ; " + x.lon.ToString();
                feature["Lintang"] = x.lat;
                feature["Bujur"] = x.lon;
                feature["Alamat"] = x.alamat;
                feature["Telpon"] = x.nomor_telp;
                feature["Penanggung Jawab"] = x.penanggung_jawab;
                feature["Keterangan"] = x.keterangan;

                feature.Styles = new List<IStyle>
                {
                    // CreateBitmapStyle(bitmapId, bitmapHeight),                    
                    CreateCalloutStyle(x.nama_titik, feature.ToStringOfKeyValuePairs())

                };
                hsl.Add(feature);
            }
            return hsl;
        }

        public async Task<IEnumerable<IFeature>> Bhabin_MakeFeature()
        {
            var obj1 = await PostPetaKantorNonpolisi("bhabin");
            MdlKantorBhabin[] xArray = obj1.bhabin;

            List<IFeature> hsl = new List<IFeature>();
            foreach (var x in xArray)
            {
                var feature = new PointFeature(SphericalMercator.FromLonLat(x.lng, x.lat).ToMPoint());
                // feature["Koordinat"] = x.lat.ToString() + " ; " + x.lng.ToString();
                feature["Lintang"] = x.lat;
                feature["Bujur"] = x.lng;
                feature["Alamat"] = x.alamat;
                // feature["Telpon"] = x.nomor_telp;
                feature["Personil"] = x.nama_personil + " / " + x.pangkat + " / " + x.nrp;
                feature["Kantor"] = x.nama_kantor;
                feature["POLSEK"] = x.nama_polsek;

                feature.Styles = new List<IStyle>
                {
                    // CreateBitmapStyle(bitmapId, bitmapHeight),                    
                    CreateCalloutStyle(x.name, feature.ToStringOfKeyValuePairs())

                };
                hsl.Add(feature);
            }
            return hsl;
        }

        public async Task<IEnumerable<IFeature>> Bpk_MakeFeature()
        {
            var obj1 = await PostPetaKantorNonpolisi("bpk");
            MdlKantorBpk[] xArray = obj1.onbpk;

            List<IFeature> hsl = new List<IFeature>();
            foreach (var x in xArray)
            {
                var feature = new PointFeature(SphericalMercator.FromLonLat(x.lng, x.lat).ToMPoint());
                // feature["Koordinat"] = x.lat.ToString() + " ; " + x.lng.ToString();
                feature["Lintang"] = x.lat;
                feature["Bujur"] = x.lng;
                feature["Alamat"] = x.alamat;
                feature["Telpon"] = x.nomor_telp;
                feature["Penanggung Jawab"] = x.penanggung_jawab;
                
                feature.Styles = new List<IStyle>
                {
                    // CreateBitmapStyle(bitmapId, bitmapHeight),                    
                    CreateCalloutStyle(x.nama_bpk, feature.ToStringOfKeyValuePairs())

                };
                hsl.Add(feature);
            }
            return hsl;
        }

    }


}
