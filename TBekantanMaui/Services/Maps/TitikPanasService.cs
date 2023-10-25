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
using SkiaSharp.Views.Maui.Controls;
using SkiaSharp.Views.Maui;




// https://mapsui.com/samples/
namespace TBekantanMaui.Services.Maps
{
    public class TitikPanasService : MyBasicHttpService
    {
        public string Provinsi { get; private set; }
        public DateTime TanggalAwal { get; private set; }
        public DateTime TanggalAkhir { get; private set; }
        public bool IsHigh { get; private set; }
        public bool IsMedium { get; private set; }
        public bool IsLow { get; private set; }



        public TitikPanasService()
        {
            Provinsi = string.Empty;
            TanggalAkhir = DateTime.Today.AddDays(1);
            TanggalAwal = DateTime.Today;
        }

        public TitikPanasService(string provinsi, DateTime tanggal_awal, DateTime tanggal_akhir,
            bool isHigh = true, bool isMedium = true, bool isLow = true)
        {
            Provinsi = provinsi;
            TanggalAwal = tanggal_awal;
            TanggalAkhir = tanggal_akhir;
            IsHigh = isHigh;
            IsMedium = isMedium;
            IsLow = isLow;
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

        public IEnumerable<IFeature> TitikPanas_MakeFeature(MdlPetaPanas[] mfire)
        {
            // var bitmapId = typeof(MainPage).LoadBitmapId(@"Resources.Images.pin_api_kuning.png");
            var apihijau_bitmapId = typeof(MainPage).LoadBitmapId(@"Resources.Images.pin_api_hijau.png");
            var apikuning_bitmapId = typeof(MainPage).LoadBitmapId(@"Resources.Images.pin_api_kuning.png");
            var apimerah_bitmapId = typeof(MainPage).LoadBitmapId(@"Resources.Images.pin_api_merah.png");

            var bitmapHeight = 128; // To set the offset correct we need to know the bitmap height

            List<MdlPetaPanas> realList = new List<MdlPetaPanas>();
            #region Filter tingkat kepercayaan
            if (IsHigh)
            {
                realList.AddRange(mfire.Where(x => x.tingkat_percaya >= 9));
            }
            if (IsMedium)
            {
                realList.AddRange(mfire.Where(x => x.tingkat_percaya == 8));
            }
            if (IsLow)
            {
                realList.AddRange(mfire.Where(x => x.tingkat_percaya < 8));
            }

            #endregion

            List<IFeature> hsl = new List<IFeature>();
            foreach (var x in realList)
            {
                var feature = new PointFeature(SphericalMercator.FromLonLat(x.lng, x.lat).ToMPoint());                                
                
                feature["Lintang"] = x.lat;
                feature["Bujur"] = x.lng;
                feature["Lokasi"] = x.kecamatan + ", " + x.kabupaten + ", " + x.provinsi;
                feature["Waktu"] = x.date + " " + x.time;
                feature["Satelit"] = x.satelit;

                // tambahan field untuk menghitung tingkat_kepercayaan dan klik peta
                feature["T.Kepercayaan"] = x.tingkat_percaya;                
                // feature["maps"] = "https://www.google.com/maps/search/?api=1&query=" + x.lat + "," + x.lng + "";
                //byFarisi----------------------------



                if (x.tingkat_percaya >= 9)
                {
                    feature.Styles = new List<IStyle>
                    {
                        CreateBitmapStyle(apimerah_bitmapId, bitmapHeight),
                        CreateCalloutStyle(feature.ToStringOfKeyValuePairs()),                        
                    };
                }
                else if (x.tingkat_percaya == 8)
                {
                    feature.Styles = new List<IStyle>
                    {
                        CreateBitmapStyle(apikuning_bitmapId, bitmapHeight),
                        CreateCalloutStyle(feature.ToStringOfKeyValuePairs())
                    };
                }
                else
                {
                    feature.Styles = new List<IStyle>
                    {
                        CreateBitmapStyle(apihijau_bitmapId, bitmapHeight),
                        CreateCalloutStyle(feature.ToStringOfKeyValuePairs())

                    };
                }

                
                
                var calloutContent = new SKCanvasView();
                calloutContent.PaintSurface += (sender, e) =>
                {
                    var surface = e.Surface;
                    var canvas = surface.Canvas;

                    // Draw a label with a clickable link
                    var paint = new SkiaSharp.SKPaint
                    {
                        Color = SkiaSharp.SKColors.Black,
                        TextSize = 20.0f,
                    };

                    canvas.DrawText("Location Information", 10, 30, paint);

                    // Define a clickable link
                    var clickableArea = new SkiaSharp.SKRect(10, 50, 200, 70);

                    // Draw an underlined link
                    paint.Color = SkiaSharp.SKColors.Blue;
                    // paint.IsUnderlineText = true;
                    canvas.DrawText("Click me!", 10, 65, paint);

                    // Handle the click event for the link
                    calloutContent.Touch += (s, args) =>
                    {
                        if (args.ActionType == SKTouchAction.Pressed && clickableArea.Contains(args.Location))
                        {
                            // Open a web page or perform an action when the link is clicked
                            string url = "https://google.com"; // Replace with your desired URL
                            //Device.OpenUri(new Uri(url)); // Use Xamarin.Essentials.Device.OpenUri to open a URL
                        }
                    };
                };

                hsl.Add(feature);
            }
            return hsl;
        }

        // private static SymbolStyle CreateBitmapStyle(int bitmapId, int bitmapHeight)
        private SymbolStyle CreateBitmapStyle(int bitmapId, int bitmapHeight)
        {
            return new SymbolStyle { BitmapId = bitmapId, SymbolScale = 0.4, SymbolOffset = new Offset(0, bitmapHeight * 0.1) };
        }

        private CalloutStyle CreateCalloutStyle(string content) // (string title, string subtitle)
        {
            return new CalloutStyle
            {
                Title = content,
                TitleFont = { FontFamily = null, Size = 13, Italic = false, Bold = false },
                TitleFontColor = Mapsui.Styles.Color.Black,


                //Subtitle = subtitle,
                //SubtitleFont = { FontFamily = null, Size = 12, Italic = false, Bold = true },
                //SubtitleFontColor = Color.Gray,

                Type = CalloutType.Detail,
                MaxWidth = 220,
                RectRadius = 10,
                ShadowWidth = 4,
                Enabled = false,
                SymbolOffset = new Offset(0, SymbolStyle.DefaultHeight * 1f)
            };
        }

        //private SymbolStyle CreateYellowFireBitmapStyle()
        //{
        //    var bitmapId = typeof(MainPage).LoadBitmapId(@"Resources.Images.pin_api_kuning.png");
        //    var bitmapHeight = 128; // To set the offset correct we need to know the bitmap height
        //                            //return new SymbolStyle { BitmapId = bitmapId, SymbolScale = 0.20, SymbolOffset = new Offset(0, bitmapHeight * 0.7) };
        //    return new SymbolStyle { BitmapId = bitmapId, SymbolScale = 0.20, SymbolOffset = new Offset(0, bitmapHeight * 0.7) };
        //}

        //private SymbolStyle CreateRedFireBitmapStyle()
        //{
        //    var bitmapId = typeof(MainPage).LoadBitmapId(@"Resources.Images.pin_api_merah.png");
        //    var bitmapHeight = 128; // To set the offset correct we need to know the bitmap height
        //                            //return new SymbolStyle { BitmapId = bitmapId, SymbolScale = 0.20, SymbolOffset = new Offset(0, bitmapHeight * 0.7) };
        //    return new SymbolStyle { BitmapId = bitmapId, SymbolScale = 0.20, SymbolOffset = new Offset(0, bitmapHeight * 0.7) };
        //}



    }
}
