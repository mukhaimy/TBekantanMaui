using Mapsui;
using Mapsui.Extensions;
using Mapsui.Layers;
using Mapsui.Projections;
using Mapsui.Styles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.Services.Maps
{
   public class UserPositionLayerService
   {
      double usrLatitude = -3.316694; // latitude longitude
      double usrLongitude = 114.590111; // latitude longitude

      public async Task<MemoryLayer> CreateUserPointLayer()
      {
         var features1 = await CreateUserFeatures();
         return new MemoryLayer
         {
            Features = features1,
            IsMapInfoLayer = true,
            Name = "User",
            Style = null
         };
      }

      #region Get Current Location
      //public async Task<bool> GetCachedLocation()
      //{
      //   try
      //   {
      //      Location location = await Geolocation.Default.GetLastKnownLocationAsync();

      //      if (location != null)
      //      {
      //         usrLatitude = location.Latitude;
      //         usrLongitude = location.Longitude;
      //         return true;
      //      }
      //      return false;
      //         // return $"Latitude: {location.Latitude}, Longitude: {location.Longitude}, Altitude: {location.Altitude}";
      //   }
      //   catch (FeatureNotSupportedException fnsEx)
      //   {
      //      // Handle not supported on device exception
      //      return false;
      //   }
      //   catch (FeatureNotEnabledException fneEx)
      //   {
      //      // Handle not enabled on device exception
      //      return false;
      //   }
      //   catch (PermissionException pEx)
      //   {
      //      // Handle permission exception
      //      return false;
      //   }
      //   catch (Exception ex)
      //   {
      //      // Unable to get location
      //      return false;
      //   }         
      //}

      private CancellationTokenSource _cancelTokenSource;
      private bool _isCheckingLocation;

      public async Task<Location> GetCurrentLocation()
      {
         try
         {
            _isCheckingLocation = true;

            GeolocationRequest request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));

            _cancelTokenSource = new CancellationTokenSource();

            Location location = await Geolocation.Default.GetLocationAsync(request, _cancelTokenSource.Token);

            if (location != null)
               Console.WriteLine($"Latitude: {location.Latitude}, Longitude: {location.Longitude}, Altitude: {location.Altitude}");

            // _isCheckingLocation = false;

            return location;
         }
         // Catch one of the following exceptions:
         //   FeatureNotSupportedException
         //   FeatureNotEnabledException
         //   PermissionException
         catch (Exception ex)
         {
            // Unable to get location
            Console.WriteLine("ERR: " + ex.Message);
            _isCheckingLocation = false;
            return null;
         }

      }

      public void CancelRequest()
      {
         if (_isCheckingLocation && _cancelTokenSource != null && _cancelTokenSource.IsCancellationRequested == false)
            _cancelTokenSource.Cancel();
      }
      #endregion


      #region Current Position Layer
      private SymbolStyle CreateUserBitmapStyle()
      {
         // For this sample we get the bitmap from an embedded resouce
         // but you could get the data stream from the web or anywhere
         // else.      
         var bitmapId = typeof(MainPage).LoadBitmapId(@"Resources.Images.pin_user_location.png");
         var bitmapHeight = 128; // To set the offset correct we need to know the bitmap height
         return new SymbolStyle { BitmapId = bitmapId, SymbolScale = 0.40, SymbolOffset = new Offset(0, bitmapHeight * 0.4) };
      }



      public async Task<IEnumerable<IFeature>> CreateUserFeatures()
      {
         Location usrLocation = await GetCurrentLocation();
         if (usrLocation != null)
         {
            usrLongitude = usrLocation.Longitude;
            usrLatitude = usrLocation.Latitude;
         }
         //if (GetCachedLocation().GetAwaiter().GetResult() == false)
         //{
         //   return new List<IFeature>() { };
         //}
         return new List<IFeature>()
         {
            new PointFeature(SphericalMercator.FromLonLat(usrLongitude, usrLatitude).ToMPoint()) {
                Styles = new List<IStyle>
                {
                    CreateUserBitmapStyle(),
                }
            },

         };
      }

      #endregion
   }
}
