using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// https://stackoverflow.com/questions/76275381/an-easy-way-to-check-and-request-maui-permissions-including-bluetooth
// https://learn.microsoft.com/en-us/dotnet/maui/platform-integration/appmodel/permissions?WT.mc_id=friends-0000-jamont&tabs=windows#extending-permissions

namespace TBekantanMaui
{
    public class MyPermissions 
    {
        string appName = AppInfo.Current.Name;

        public async Task<bool> RequestPermission()
        {
            PermissionStatus locationStatus = await CheckPermissions<Permissions.LocationWhenInUse>("LOCATION", 
                "This [" + appName + "] uses the location tagging facility for reporting incidents of forest or land fires or other disasters. Likewise with the tagging of related offices such as the Fire Department office."
                +
                "\nLocation is the position indicating the occurrence of an incident or the location of a building related to a fire or other disaster."
                +
                "\nThere is no location marking activity in the background."
                +
                "\nLocation features we use include tagging fires, other disasters, and illegal mining. Along with the marking of important offices, namely the fire department."
                +
                "\nNo ads are included in this application.");
            PermissionStatus cameraStatus = await CheckPermissions<Permissions.Camera>("CAMERA", "This [" + appName + "] uses the CAMERA to provide reports on Forest / Land Fires and Case Incidents. Likewise with photos of related offices such as the Fire Department.");
            PermissionStatus storageWriteStatus = await CheckPermissions<Permissions.StorageWrite>("Storage Write", "This [" + appName + "] uses the Storage Write to temporarily save the photo");
            PermissionStatus storageReadStatus = await CheckPermissions<Permissions.StorageRead>("Storage Read", "This [" + appName + "] uses the Storage Read to get photos for incident reports.");

            return true;
            //PermissionStatus storageWriteStatus = await CheckPermissions<Permissions.StorageWrite>("Storage Write", "This [" + appName + "] uses the Storage Write to temporarily save the photo");
            //PermissionStatus storageReadStatus = await CheckPermissions<Permissions.StorageRead>("Storage Read", "This [" + appName + "] uses the Storage Read to get photos for incident reports.");
        }

        private async Task<PermissionStatus> CheckPermissions<TPermission>(string permissionType,  string requestMsg) where TPermission : Permissions.BasePermission, new()
        {
            PermissionStatus status = await Permissions.CheckStatusAsync<TPermission>();

            if (status == PermissionStatus.Granted)
            {
                return status;
            }
            Console.WriteLine(status);
            Console.WriteLine(status);
            //if (status == PermissionStatus.Unknown || Permissions.ShouldShowRationale<TPermission>())
            //{
            //    await Shell.Current.DisplayAlert(permissionType + " Permission", requestMsg, "OK");
            //}

            //if (status != PermissionStatus.Granted)
            //{
            //    status = await Permissions.RequestAsync<TPermission>();
            //}

            // https://cmbdn.cognex.com/v2.7.x/knowledge/net-maui/requesting-camera-permission-for-phone-camera-scanner-for-android-only
            if (Permissions.ShouldShowRationale<TPermission>() || status == PermissionStatus.Denied || status == PermissionStatus.Unknown)
            {
                var isAllow = await Shell.Current.DisplayAlert(permissionType + " Permission",
                    requestMsg, "OK", "Cancel");
                if (isAllow)
                {
                    status = await Permissions.RequestAsync<TPermission>();
                }
            }
            return status;
        }

        public static async Task<bool> IsLocationGranted()
        {
            PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

            if (status == PermissionStatus.Granted)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
