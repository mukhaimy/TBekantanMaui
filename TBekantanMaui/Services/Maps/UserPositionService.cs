using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TBekantanMaui.WApiModels.nominatim;

namespace TBekantanMaui.Services.Maps
{
    public class UserPositionService
    {
        private static async Task<string> BasicGetStringAsync(string baseAddress, string path)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseAddress);
                var responseTask = client.GetAsync(path);
                responseTask.Wait();

                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = await result.Content.ReadAsStringAsync();
                    return readTask;
                }
            }
            return string.Empty;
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

        public async Task<string> GetLocationName(Location location)
        {
            if (location == null)
                return string.Empty;

            string parameters = $"reverse?format=json&lat={location.Latitude}&lon={location.Longitude}".Replace(',', '.');
            string jsonResult = await BasicGetStringAsync("https://nominatim.openstreetmap.org/", parameters);
            ObjGeolocationNominatim hslLocation = JsonConvert.DeserializeObject<ObjGeolocationNominatim>(jsonResult);

            if (hslLocation != null)
            {
                return hslLocation.display_name;
            }
            return string.Empty;
        }

        public string CreateCaptionText(Location location, string address)
        {
            string hsl = Preferences.Get("nama_person", "name?");
            hsl += " / " + Preferences.Get("username", "username?") + "##";

            hsl += DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss") +" |  ";
            if (location != null)
            {
                hsl += " Lng.:" + location.Longitude.ToString() + " ; Lat.:" + location.Latitude.ToString() + "; ##";
            }
            hsl += address;

            return hsl;
        }

        

    }
}
