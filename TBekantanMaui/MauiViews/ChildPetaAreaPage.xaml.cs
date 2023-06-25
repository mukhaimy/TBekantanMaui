using Mapsui.Projections;
using Mapsui.Tiling;
using Map = Mapsui.Map;
using Mapsui.Extensions;
using Mapsui;


namespace TBekantanMaui.MauiViews;

public partial class ChildPetaAreaPage : ContentPage
{
   bool isFirstLoad = true;


   public ChildPetaAreaPage()
   {
      InitializeComponent();

      this.Loaded += ChildPetaAreaPage_Loaded;
   }

   private async void ChildPetaAreaPage_Loaded(object sender, EventArgs e)
   {
      mapCtrl.Map = await CreateBaseKalimantanMap();

      if (isFirstLoad)
      {
         Services.Maps.UserPositionLayerService layerService = new Services.Maps.UserPositionLayerService();
         var userpositionLayer = await layerService.CreateUserPointLayer();
         mapCtrl.Map.Layers.Add(userpositionLayer);        
      }
      isFirstLoad = false;
   }

   public Task<Map> CreateBaseKalimantanMap()
   {
      var map = new Map();
      map.Layers.Add(OpenStreetMap.CreateTileLayer());

      var sphericalMercatorCoordinate = SphericalMercator.FromLonLat(115.283758, -3.092642).ToMPoint();
      map.Home = n => n.CenterOnAndZoomTo(sphericalMercatorCoordinate, n.Resolutions[5]);

      return Task.FromResult(map);
   }

   private async void btnTitikApi_Clicked(object sender, EventArgs e)
   {
      
      Services.Maps.TitikFireService service = new Services.Maps.TitikFireService("KALIMANTAN SELATAN",
         new DateTime(2023, 6, 10), new DateTime(2023, 6, 12));

      mapCtrl.Map = await service.CreateMapAsync();      

   }

   
}