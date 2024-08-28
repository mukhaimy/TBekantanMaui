using Mapsui.Widgets;
using Mapsui.Extensions;
using Mapsui.Layers;
using Mapsui.Projections;
using Mapsui.Styles;
using Mapsui.Tiling;
using Mapsui;
using Map = Mapsui.Map;

using TBekantanMaui.WApiModels.Peta;
using CommunityToolkit.Maui.Views;
using System.Diagnostics;
using TBekantanMaui.Services.Maps;
using TBekantanMaui.WApiModels;
using System;
using Microsoft.Maui.ApplicationModel;
using static Microsoft.Maui.ApplicationModel.Permissions;


namespace TBekantanMaui.MauiViews;

public partial class ChildPetaArea2Page : ContentPage
{
    bool _isUserPositionExist = false;
    double _userPositionLon = 114.590111;
    double _userPositionLat = -3.316694;
    List<MdlJenisKegiatan> _jenisKegiatan;

    int ixHyperlinkWidget = -1;


    //variable umum supaya bisa pindah value antar function untuk TextBox 
    public static ObjPetaPanas widgetFires;
    //public static IEnumerable<IFeature> widgetFires;
    //byFarisi----------------------------------------

    public ChildPetaArea2Page()
    {
        InitializeComponent();
        this.Loaded += ChildPetaArea2Page_Loaded;
    }

    private async void ChildPetaArea2Page_Loaded(object sender, EventArgs e)
    {
        mapCtrl.Map = await CreateMapAsync(); // await TitikPanas_CreateMapAsync();

        // _jenisKegiatan = await Services.BasicBekantanApiQuery.PostJenisKegiatan("2");
        _jenisKegiatan = MdlJenisKegiatan.BasicsetLaporPencegahan();

    }

    #region Basic Map

    public async Task<Map> CreateMapAsync()
    {
        var map = new Map();
        map.Layers.Add(OpenStreetMap.CreateTileLayer());

        var sphericalMercatorCoordinate = SphericalMercator.FromLonLat(115.283758, -3.092642).ToMPoint();
        
        map.Home = n => n.CenterOnAndZoomTo(sphericalMercatorCoordinate, n.Resolutions[5]);

        Services.Maps.UserPositionLayerService userlayerService = new Services.Maps.UserPositionLayerService();
        // var userpositionLayer = await layerService.CreateUserPointLayer();
        Location usrLocation = await userlayerService.GetCurrentLocation();
        if (usrLocation != null)
        {
            _isUserPositionExist = true;
            _userPositionLon = usrLocation.Longitude;
            _userPositionLat = usrLocation.Latitude;
        }
        // mapCtrl.Map.Layers.Add(userpositionLayer);

        map.Layers.Add(CreatePointLayer());
        map.Info += MapOnInfo;

        return map;
    }

    // private static SymbolStyle CreateBitmapStyle(int bitmapId, int bitmapHeight)
    private SymbolStyle CreateBitmapStyle(int bitmapId, int bitmapHeight)
    {
        return new SymbolStyle { BitmapId = bitmapId, SymbolScale = 0.4, SymbolOffset = new Offset(0, bitmapHeight * 0.1) };
    }

    // private static MemoryLayer CreatePointLayer
    private MemoryLayer CreatePointLayer()
    {
        return new MemoryLayer
        {
            Features = CreateSampleFeatures(),
            IsMapInfoLayer = true,
            Name = "User Position",
            Style = null
        };
    }

    private MemoryLayer CreatePointLayer(string name, IEnumerable<IFeature> features, Mapsui.Styles.Style style = null)
    {
        return new MemoryLayer
        {
            Features = features,
            IsMapInfoLayer = true,
            Name = name,
            Style = style
        };
    }

    private void CleanNonbaseLayer(LayerCollection layers)
    {
        //var lastLayer = mapCtrl.Map.Layers[mapCtrl.Map.Layers.Count - 1];
        //mapCtrl.Map.Layers.Remove(lastLayer);
        int nLayer = layers.Count;
        while (nLayer > 1)
        {
            var lastLayer = mapCtrl.Map.Layers[nLayer - 1];
            layers.Remove(lastLayer);
            --nLayer;
        }
    }

    private static IWidget CreateHyperlink(string text, string url,
       Mapsui.Widgets.VerticalAlignment verticalAlignment, Mapsui.Widgets.HorizontalAlignment horizontalAlignment)
    {
        return new Hyperlink()
        {
            Text = text,
            Url = url,
            VerticalAlignment = verticalAlignment,
            HorizontalAlignment = horizontalAlignment,
            MarginX = 30,
            MarginY = 30,
            PaddingX = 4,
            PaddingY = 4,
            CornerRadius = 4,
            BackColor = new Mapsui.Styles.Color(23, 162, 184),
            TextColor = Mapsui.Styles.Color.White,
        };
    }


    static void RemoveRuteHyperlink(System.Collections.Concurrent.ConcurrentQueue<IWidget> queue)
    {
        try
        {
            IWidget removedItem;
            bool itemFound = false;

            int nElem = queue.Count();
            // Dequeue and enqueue items until you find the item to remove
            // while (queue.TryDequeue(out removedItem))
            for (int i = 0; i < nElem; i++)
            {
                queue.TryDequeue(out removedItem);
                if (removedItem.GetType() == typeof(Mapsui.Widgets.Hyperlink))
                {
                    Mapsui.Widgets.Hyperlink h1 = removedItem as Mapsui.Widgets.Hyperlink;
                    if (h1.Text == "Rute Lokasi2")
                    {
                        itemFound = true;
                        break; // Skip enqueuing the item to be removed
                    }
                }

                queue.Enqueue(removedItem);
            }

            if (!itemFound)
            {
                Console.WriteLine("Item not found in the ConcurrentQueue.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"RemoveRuteHyperlink ERR: {ex.Message}");
        }
        
    }

    // private static void MapOnInfo
    private void MapOnInfo(object sender, MapInfoEventArgs e)
    {
        try
        {
            var calloutStyle = e.MapInfo?.Feature?.Styles.Where(s => s is CalloutStyle).Cast<CalloutStyle>().FirstOrDefault();
            if (calloutStyle != null)
            {
                if (ixHyperlinkWidget >= 0)
                {
                    RemoveRuteHyperlink(mapCtrl.Map.Widgets);
                    ixHyperlinkWidget = -1;
                }
                calloutStyle.Enabled = !calloutStyle.Enabled;
                if (calloutStyle.Enabled)
                {
                    var lat = e.MapInfo?.Feature?["Lintang"].ToString().Replace(",", ".");
                    var lng = e.MapInfo?.Feature?["Bujur"].ToString().Replace(",", ".");
                    var alamat = $"https://www.google.com/maps/search/?api=1&query={lat},{lng}";
                    mapCtrl.Map.Widgets.Enqueue(CreateHyperlink("Rute Lokasi1", alamat,
                        Mapsui.Widgets.VerticalAlignment.Top, Mapsui.Widgets.HorizontalAlignment.Right));
                    ixHyperlinkWidget = mapCtrl.Map.Widgets.Count - 1;
                }
                else
                {
                    //var z1 = mapCtrl.Map.Widgets.ElementAt(0);
                    //mapCtrl.Map.Widgets.TryDequeue(out z1);

                }

                e.MapInfo?.Layer?.DataHasChanged(); // To trigger a refresh of graphics.
            }
        }
        catch (Exception ex)
        {
            // await DisplayAlert("MapOnInfo", "Tidak ada titik panas yang terdapat berdasarkan filter.", "OK");
            Console.WriteLine($"MapOnInfo ERR: {ex.Message}");
        }
        
    }

    // private static IEnumerable CreateSampleFeatures
    private IEnumerable<IFeature> CreateSampleFeatures()
    {
        int bitmapId = typeof(MainPage).LoadBitmapId(@"Resources.Images.pin_user_location.png");
        if (_isUserPositionExist)
        {
            string nama_person = Preferences.Get("nama_person", "?");
            var feature = new PointFeature(SphericalMercator.FromLonLat(_userPositionLon, _userPositionLat).ToMPoint());
            feature["Lintang"] = _userPositionLon;
            feature["Bujur"] = _userPositionLat;
            feature["Person"] = nama_person;
            feature["Waktu"] = DateTime.Now.ToLongTimeString();
            feature.Styles = new List<IStyle>{
                    CreateBitmapStyle(bitmapId, 128),
                    CreateCalloutStyle(feature.ToStringOfKeyValuePairs())

                };

            return new List<IFeature>()
            {
                feature
            };
        }
        else
        {
            var feature = new PointFeature(SphericalMercator.FromLonLat(114.590111, -3.316694).ToMPoint());
            feature["Lintang"] = 114.590111;
            feature["Bujur"] = -3.316694;
            feature["Lokasi"] = "Banjarmasin";
            feature["Waktu"] = DateTime.Now.ToLongTimeString();
            feature.Styles = new List<IStyle>{
                    CreateBitmapStyle(bitmapId, 128),
                    CreateCalloutStyle(feature.ToStringOfKeyValuePairs())

                };

            return new List<IFeature>()
            {
                feature
            };
        }

    }

    // private static CalloutStyle CreateCalloutStyle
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

    // private static CalloutStyle CreateCalloutStyle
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
    #endregion

    #region Current Location
    private async Task<MemoryLayer> MakeUserPositionLayer()
    {
        Services.Maps.UserPositionLayerService layerService = new Services.Maps.UserPositionLayerService();
        var userpositionLayer = await layerService.CreateUserPointLayer();
        return userpositionLayer;
    }



    #endregion

    #region Button Action

    #region Titik Panas
    // function Text Box Mapsui      
    private static IWidget CreateTextBox(string text, Mapsui.Widgets.VerticalAlignment verticalAlignment, Mapsui.Widgets.HorizontalAlignment horizontalAlignment, ObjPetaPanas widgetFiresParam)
    {
        int PHigh = 0;
        int PMedium = 0;
        int PLow = 0;
        int PTotal = 0;

        if (widgetFiresParam != null)
        {
            foreach (MdlPetaPanas dataPanas in widgetFiresParam.data)
            {
                ++PTotal;
                if (dataPanas.tingkat_percaya <= 7)
                    ++PLow;
                else if (dataPanas.tingkat_percaya == 8)
                    ++PMedium;
                else
                    ++PHigh;

            }

        }

        int[] TitikPanas = { PHigh, PMedium, PLow, PTotal };
        string[] StrTitikPanas = TitikPanas.Select(x => x.ToString()).ToArray();
        string keteranganPanas; // = "High: {0} Medium: {1} Low: {2} || Total {3}";
        string pemisah = " / ";

        keteranganPanas = "";//"Panas " + Environment.NewLine;
        keteranganPanas += "H: " + PHigh.ToString() + pemisah;
        keteranganPanas += "M: " + PMedium.ToString() + pemisah;
        keteranganPanas += "L: " + PLow.ToString() + pemisah;
        keteranganPanas += "TOTAL: " + PTotal.ToString();

        return new TextBox()
        {
            Text = keteranganPanas,// String.Format(KeteranganPanas, StrTitikPanas),
            VerticalAlignment = verticalAlignment,
            HorizontalAlignment = horizontalAlignment,
            MarginX = 10,
            MarginY = 10,
            PaddingX = 4,
            PaddingY = 4,
            CornerRadius = 4,
            BackColor = new Mapsui.Styles.Color(108, 117, 125),
            TextColor = Mapsui.Styles.Color.White,
        };
    }

    private static IWidget MyCreateTextBox(string text, int addMarginY)
    {

        return new TextBox()
        {            
            Text = text,// String.Format(KeteranganPanas, StrTitikPanas),
            VerticalAlignment = Mapsui.Widgets.VerticalAlignment.Top,
            HorizontalAlignment = Mapsui.Widgets.HorizontalAlignment.Left,
            MarginX = 20,
            MarginY = 20 + addMarginY,
            PaddingX = 4,
            PaddingY = 4,
            CornerRadius = 0,            
            Height = 14,            
            TextColor = Mapsui.Styles.Color.White,
            BackColor = Mapsui.Styles.Color.GoldenRod,
        };
    }
    //byFarisi-----------------


    private async void btnTitikPanas_Clicked(object sender, EventArgs e)
    {
        var popup = new MauiPopups.FilterTitikPanasPopup();
        try
        {
            RemoveRuteHyperlink(mapCtrl.Map.Widgets);

            var result = await this.ShowPopupAsync(popup);

            if (result is bool boolResult)
            {
                if (boolResult)
                {
                    // if (popup.TanggalAwal > popup.TanggalAkhir)
                    DateTime d0 = popup.TanggalAwal;
                    DateTime d1 = popup.TanggalAkhir;
                    bool isTHigh = popup.IsHigh;
                    bool isTMedium = popup.IsMedium;
                    bool isTLow = popup.IsLow;
                    if (d0 > d1)
                    {
                        (d0, d1) = (d1, d0);
                    }
                    Services.Maps.TitikPanasService service =
                        new Services.Maps.TitikPanasService(popup.Provinsi, d0, d1, isTHigh, isTMedium, isTLow);

                    ObjPetaPanas xfire = await service.PostPetaApi();

                    IEnumerable<IFeature> features = service.TitikPanas_MakeFeature(xfire.data);

                    CleanNonbaseLayer(mapCtrl.Map.Layers);
                    mapCtrl.Map.Layers.Add(CreatePointLayer("Titik Panas", features));

                    // update widget data titik panas di textbox
                    // mapCtrl.Map.Widgets.Add(CreateTextBox("Sebaran Panas", Mapsui.Widgets.VerticalAlignment.Top, Mapsui.Widgets.HorizontalAlignment.Left, xfire));
                    //byFarisi---------------

                    // Mukhaimy Improve
                    // --------------------
                    if (xfire.data.Count() > 0)
                    {
                        // tambah Pertulisan Jumlah Panas
                        mapCtrl.Map.Widgets.Add(new Mapsui.Widgets.BoxWidget.BoxWidget()
                        {
                            HorizontalAlignment = Mapsui.Widgets.HorizontalAlignment.Left,
                            VerticalAlignment = Mapsui.Widgets.VerticalAlignment.Top,
                            MarginX = 10,
                            MarginY = 14,
                            Width = 100,
                            Height = 70,
                            BackColor = Mapsui.Styles.Color.GoldenRod,                            
                        });
                        int[] nPanas = HitungTotalPanas(xfire);
                        int aPos = 0;
                        mapCtrl.Map.Widgets.Add(MyCreateTextBox($"HIGH : {nPanas[0]}", aPos));
                        aPos += 14;
                        mapCtrl.Map.Widgets.Add(MyCreateTextBox($"MID  : {nPanas[1]}", aPos));
                        aPos += 14;
                        mapCtrl.Map.Widgets.Add(MyCreateTextBox($"LOW  : {nPanas[2]}", aPos));
                        aPos += 14;
                        mapCtrl.Map.Widgets.Add(MyCreateTextBox($"TOTAL: {nPanas[3]}", aPos));
                    }
                    else
                    {
                        await DisplayAlert("Titik panas", "Tidak ada titik panas yang terdapat berdasarkan filter.", "OK");
                    }
                }
                else
                {
                    // No was tapped
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(">>: ERR: " + ex.Message);
            if (ex.InnerException != null)
            {
                Console.WriteLine(ex.InnerException?.Message);
            }
        }

    }

    /// <summary>
    /// hsl[0] --> Total Kepercayaan HIGH
    /// hsl[1] --> Total Kepercayaan MEDIUM
    /// hsl[2] --> Total Kepercayaan LOW
    /// hsl[3] --> Total keseluruhan
    /// </summary>
    /// <param name="xfire"></param>
    /// <returns></returns>
    private int[] HitungTotalPanas(ObjPetaPanas xfire)
    {
        int PHigh = 0;
        int PMedium = 0;
        int PLow = 0;
        int PTotal = 0;

        foreach (MdlPetaPanas dataPanas in xfire.data)
        {
            ++PTotal;
            if (dataPanas.tingkat_percaya <= 7)
                ++PLow;
            else if (dataPanas.tingkat_percaya == 8)
                ++PMedium;
            else
                ++PHigh;
        }
        int[] hsl = { PHigh, PMedium, PLow, PTotal };

        return hsl;
    }


    //private IEnumerable<IFeature> TitikPanas_MakeFeature(MdlPetaFire[] mfire)
    //{
    //    var bitmapId = typeof(MainPage).LoadBitmapId(@"Resources.Images.pin_api_kuning.png");
    //    var bitmapHeight = 128; // To set the offset correct we need to know the bitmap height

    //    List<IFeature> hsl = new List<IFeature>();
    //    foreach (var x in mfire)
    //    {
    //        var feature = new PointFeature(SphericalMercator.FromLonLat(x.lng, x.lat).ToMPoint());
    //        feature["Lintang"] = x.lat;
    //        feature["Bujur"] = x.lng;
    //        feature["Lokasi"] = x.kecamatan + ", " + x.kabupaten + ", " + x.provinsi;
    //        feature["Waktu"] = x.date + " " + x.time;
    //        feature["Satelit"] = x.satelit;            


    //        feature.Styles = new List<IStyle>
    //            {
    //                CreateBitmapStyle(bitmapId, bitmapHeight),
    //                CreateCalloutStyle(feature.ToStringOfKeyValuePairs())

    //            };
    //        hsl.Add(feature);
    //    }
    //    return hsl;
    //}
    //
    #endregion

    #region Kantor Lembaga
    private async void btnFilterKesatuan_Clicked(object sender, EventArgs e)
    {
        RemoveRuteHyperlink(mapCtrl.Map.Widgets);

        string action = await DisplayActionSheet("Pilih Kesatuan", "Batal", null,
            "TNI", "Pos Polisi", "Manggala Agni", "BHABIN", "BPK");

        if (string.IsNullOrEmpty(action))
            return;

        Services.Maps.KantorService service =
            new Services.Maps.KantorService();

        switch (action)
        {
            case "TNI":
                KantorTni_SetLayer();
                break;

            case "Pos Polisi":
                KantorPospol_SetLayer();
                break;

            case "Manggala Agni":
                KantorManggalaAgni_SetLayer();
                break;

            case "BHABIN":
                KantorBhabin_SetLayer();
                break;

            case "BPK":
                KantorBpk_SetLayer();
                break;

            default:
                break;
        }

    }

    private async void KantorTni_SetLayer()
    {
        KantorService kantorService = new KantorService();
        IEnumerable<IFeature> features = await kantorService.KantorTni_MakeFeature(); // TitikPanas_MakeFeature(xfire.data);
        CleanNonbaseLayer(mapCtrl.Map.Layers);
        mapCtrl.Map.Layers.Add(CreatePointLayer("Kantor TNI", features,
            SymbolStyles.CreatePinStyle(pinColor: Mapsui.Styles.Color.Red, symbolScale: 0.7)));
    }

    private async void KantorPospol_SetLayer()
    {
        KantorService kantorService = new KantorService();
        IEnumerable<IFeature> features = await kantorService.KantorPospol_MakeFeature(); // TitikPanas_MakeFeature(xfire.data);
        CleanNonbaseLayer(mapCtrl.Map.Layers);
        mapCtrl.Map.Layers.Add(CreatePointLayer("POSPOL", features,
            SymbolStyles.CreatePinStyle(pinColor: Mapsui.Styles.Color.Red, symbolScale: 0.7)));
    }

    private async void KantorManggalaAgni_SetLayer()
    {
        KantorService kantorService = new KantorService();
        IEnumerable<IFeature> features = await kantorService.ManggalaAgni_MakeFeature(); // TitikPanas_MakeFeature(xfire.data);
        CleanNonbaseLayer(mapCtrl.Map.Layers);
        mapCtrl.Map.Layers.Add(CreatePointLayer("Manggala Agni", features,
            SymbolStyles.CreatePinStyle(pinColor: Mapsui.Styles.Color.Red, symbolScale: 0.7)));
    }

    private async void KantorBhabin_SetLayer()
    {
        KantorService kantorService = new KantorService();
        IEnumerable<IFeature> features = await kantorService.Bhabin_MakeFeature(); // TitikPanas_MakeFeature(xfire.data);
        CleanNonbaseLayer(mapCtrl.Map.Layers);
        mapCtrl.Map.Layers.Add(CreatePointLayer("Bhabin", features,
            SymbolStyles.CreatePinStyle(pinColor: Mapsui.Styles.Color.Red, symbolScale: 0.7)));
    }

    private async void KantorBpk_SetLayer()
    {
        KantorService kantorService = new KantorService();
        IEnumerable<IFeature> features = await kantorService.Bpk_MakeFeature(); // TitikPanas_MakeFeature(xfire.data);
        CleanNonbaseLayer(mapCtrl.Map.Layers);
        mapCtrl.Map.Layers.Add(CreatePointLayer("BPK", features,
            SymbolStyles.CreatePinStyle(pinColor: Mapsui.Styles.Color.Red, symbolScale: 0.7)));
    }

    #endregion

    #region Polres dan Polda
    private async void btnFilterPolisi_Clicked(object sender, EventArgs e)
    {
        RemoveRuteHyperlink(mapCtrl.Map.Widgets);

        Services.Maps.KantorService service =
            new Services.Maps.KantorService();

        PolisiMapService polisiMapService = new PolisiMapService();
        IEnumerable<IFeature> features = await polisiMapService.KantorPolres_MakeFeature(); // TitikPanas_MakeFeature(xfire.data);
        CleanNonbaseLayer(mapCtrl.Map.Layers);
        mapCtrl.Map.Layers.Add(CreatePointLayer("POLRES", features));
    }

    private async void btnFilterPolisi2_Clicked(object sender, EventArgs e)
    {
        RemoveRuteHyperlink(mapCtrl.Map.Widgets);

        PolisiMapService polisiMapService = new PolisiMapService();
        var dicPolres = await polisiMapService.GetKodePolres();
        List<string> lstPolresName = new List<string>();
        foreach (var item in dicPolres)
        {
            lstPolresName.Add(item.Value);
        }
        //string[] strlistPolres = 
        string action = await DisplayActionSheet("Pilih Wilayah POLRES", "Batal", null, lstPolresName.ToArray());

        if (string.IsNullOrEmpty(action))
            return;

        int id_kantor = dicPolres.FirstOrDefault(x => x.Value == action).Key;

        IEnumerable<IFeature> features = await polisiMapService.KantorPolsek_MakeFeature(id_kantor); // TitikPanas_MakeFeature(xfire.data);
        CleanNonbaseLayer(mapCtrl.Map.Layers);
        mapCtrl.Map.Layers.Add(CreatePointLayer("POLSEK", features));
    }

    #endregion

    #region Kegiatan
    private async void btnFilterData_Clicked(object sender, EventArgs e)
    {
        RemoveRuteHyperlink(mapCtrl.Map.Widgets);

        // GlobalValue.MainApiAddress/api/v1/peta/peta_kegiatan?dataKegiatan=[4]&tanggal_awal=1&tanggal_akhir=1&tanggal_awal_keg=2019-06-14&tanggal_akhir_keg=2019-08-20
        var popup = new MauiPopups.KegiatanPencegahanPopup(this._jenisKegiatan);
        var result = await this.ShowPopupAsync(popup);

        if (result is bool boolResult)
        {
            if (boolResult)
            {
                int idJenisKegiatan = popup.IdJenisKegiatan;
                DateTime d0 = popup.TanggalAwal;
                DateTime d1 = popup.TanggalAkhir;
                if (d0 > d1)
                {
                    (d0, d1) = (d1, d0);
                }
                Kegiatan_SetLayer(idJenisKegiatan, d0, d1);
            }
            else
            {
                // No was tapped
            }
        }
    }

    private async void Kegiatan_SetLayer(int idJenisKegiatan, DateTime d0, DateTime d1)
    {
        KegiatanService service1 = new KegiatanService();
        IEnumerable<IFeature> features = await service1.Kegiatan_MakeFeature(idJenisKegiatan, d0, d1); // TitikPanas_MakeFeature(xfire.data);
        CleanNonbaseLayer(mapCtrl.Map.Layers);
        mapCtrl.Map.Layers.Add(CreatePointLayer("KEGIATAN", features,
            SymbolStyles.CreatePinStyle(pinColor: Mapsui.Styles.Color.Red, symbolScale: 0.7)));
    }

    #endregion

    private async void btnrQuestion_Clicked(object sender, EventArgs e)
    {
        RemoveRuteHyperlink(mapCtrl.Map.Widgets);

        var popup = new MauiPopups.MapQuestionPopup();
        var result = await this.ShowPopupAsync(popup);

        //if (result is bool boolResult)
        //{
        //}
    }


    #endregion


}