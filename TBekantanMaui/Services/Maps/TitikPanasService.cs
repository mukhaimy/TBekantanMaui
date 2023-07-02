using Mapsui.Layers;
using Mapsui.Projections;
using Mapsui.Styles;
using Mapsui;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Map = Mapsui.Map;
using TBekantanMaui.WApiModels.Peta;
using Mapsui.Extensions;
using Mapsui.Tiling;




// https://mapsui.com/samples/
namespace TBekantanMaui.Services.Maps
{
   public class TitikPanasService : MyBasicHttpService
   {
      public string Provinsi { get; private set; }
      public DateTime TanggalAwal { get; private set; }
      public DateTime TanggalAkhir { get; private set; }



      public TitikPanasService()
      {
         Provinsi = string.Empty;
         TanggalAkhir = DateTime.Today.AddDays(1);
         TanggalAwal = DateTime.Today;
      }

      public TitikPanasService(string provinsi, DateTime tanggal_awal, DateTime tanggal_akhir)
      {
         Provinsi = provinsi;
         TanggalAwal = tanggal_awal;
         TanggalAkhir = tanggal_akhir;
      }

      #region Get Peta Fire from Web API
      public async Task<ObjPetaPanas> PostPetaApi()
      {
         string baseContent = "\"tanggal_awal\": \"" + TanggalAwal.ToString("yyyy-MM-dd") + "\"";
         baseContent += ", \"tanggal_akhir\": \"" + TanggalAkhir.ToString("yyyy-MM-dd") + "\"";
         if (!string.IsNullOrEmpty(Provinsi))
         {
            baseContent += ", \"provinsi\": \"" + Provinsi + "\"";
         }
         var httpContent = new StringContent("{ " + baseContent + " }", Encoding.UTF8, "application/json");
         string jsonResult = await BasicPostStringAsync("api/v1/peta_api/petaApi", httpContent);
         ObjPetaPanas hsl = JsonConvert.DeserializeObject<ObjPetaPanas>(jsonResult);
         return hsl;
      }

      #endregion


      public async Task<Map> CreateMapAsync()
      {
         var map = new Map();
         map.Layers.Add(OpenStreetMap.CreateTileLayer());
         var sphericalMercatorCoordinate = SphericalMercator.FromLonLat(115.283758, -3.092642).ToMPoint();
         map.Home = n => n.CenterOnAndZoomTo(map.Layers[1].Extent!.Centroid, n.Resolutions[5]);  // zoom sesuaikan

         var pointLayer = await CreatePointLayer();
         map.Layers.Add(pointLayer);
         map.Info += MapOnInfo;
                                           
         return map;
      }

      private static void MapOnInfo(object sender, MapInfoEventArgs e)
      {
         var calloutStyle = e.MapInfo?.Feature?.Styles.Where(s => s is CalloutStyle).Cast<CalloutStyle>().FirstOrDefault();
         if (calloutStyle != null)
         {
            calloutStyle.Enabled = !calloutStyle.Enabled;
            e.MapInfo?.Layer?.DataHasChanged(); // To trigger a refresh of graphics.
         }
      }

      private async Task<MemoryLayer> CreatePointLayer()
      {
         ObjPetaPanas xfire = await PostPetaApi();
         IEnumerable<IFeature> features = MakeFireFeature(xfire.data);

         return new MemoryLayer
         {
            Name = "Titik Panas",
            IsMapInfoLayer = true,
            Features = features,
            Style = null
            // Style = CreateFireBitmapStyle(),
            // Style = SymbolStyles.CreatePinStyle(symbolScale: 0.7),
         };
      }
      
      
      private IEnumerable<IFeature> MakeFireFeature(MdlPetaFire[] mfire)
      {
         return mfire.Select(x =>
         {
            var feature = new PointFeature(SphericalMercator.FromLonLat(x.lng, x.lat).ToMPoint());
            feature["Lintang"] = x.lat;
            feature["Bujur"] = x.lng;
            feature["Lokasi"] = x.kecamatan + ", " + x.kabupaten + ", " + x.provinsi;
            feature["Waktu"] = x.date + " " + x.time;
            feature["Satelit"] = x.satelit;

            feature.Styles = new List<IStyle>
                {
                    CreateFireBitmapStyle(),
                    CreateCalloutStyle(feature.ToStringOfKeyValuePairs())
                    
                };
            // feature.Styles.Add(CreateCalloutStyle(feature.ToStringOfKeyValuePairs()));
            return feature;
         });
      }

      private SymbolStyle CreateFireBitmapStyle()
      {
         var bitmapId = typeof(MainPage).LoadBitmapId(@"Resources.Images.pin_api_kuning.png");
         var bitmapHeight = 128; // To set the offset correct we need to know the bitmap height
         //return new SymbolStyle { BitmapId = bitmapId, SymbolScale = 0.20, SymbolOffset = new Offset(0, bitmapHeight * 0.7) };
         return new SymbolStyle { BitmapId = bitmapId, SymbolScale = 0.20, SymbolOffset = new Offset(0, bitmapHeight * 0.7) };
      }


      // private static CalloutStyle CreateCalloutStyle(string content)
      private CalloutStyle CreateCalloutStyle(string content)
      {

         return new CalloutStyle
         {
            Title = content,
            TitleFont = { FontFamily = null, Size = 12, Italic = false, Bold = true },
            TitleFontColor = Mapsui.Styles.Color.DarkGray,
            MaxWidth = 200,
            RectRadius = 10,
            ShadowWidth = 4,
            Enabled = true,
            Type = CalloutType.Detail,

            SymbolOffset = new Offset(0, SymbolStyle.DefaultHeight * 1f)
         };
      }


   }
}
