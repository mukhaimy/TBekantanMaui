using Mapsui.Projections;
using Mapsui.Tiling;
using Map = Mapsui.Map;
using Mapsui.Extensions;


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

      mapCtrl.Map = CreateBaseKalimantanMap().GetAwaiter().GetResult();

      if (isFirstLoad)
      {

         Services.Maps.UserPositionLayerService layerService = new Services.Maps.UserPositionLayerService();
         var userpositionLayer = await layerService.CreateUserPointLayer();
         mapCtrl.Map.Layers.Add(userpositionLayer);
         
         //if (mapCtrl.Map != null)
         //{
         //   var map1 = mapCtrl.Map;
         //   var usrLocation = GetCurrentLocation().GetAwaiter().GetResult();
         //   usrLatitude = usrLocation.Latitude;
         //   usrLongitude = usrLocation.Longitude;
         //   map1.Layers.Add(CreateUserPointLayer());
         //}
         
         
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

}