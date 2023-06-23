namespace TBekantanMaui;

public partial class App : Application
{
   public App()
   {
      InitializeComponent();

      Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MjQ5Mjk3MkAzMjMyMmUzMDJlMzBOZUxXcS9QL2t2TW5VTjF1Tk5KMW5ocmEvWFdkZHlXb3VkQ2dYcktFZDdVPQ==");
      MainPage = new AppShell();
   }
}
