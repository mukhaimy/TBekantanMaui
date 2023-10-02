namespace TBekantanMaui;

public partial class App : Application
{
   public App()
   {
      InitializeComponent();

      Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MjczNTUzNUAzMjMzMmUzMDJlMzBIcDhxWXpaaDVBY0dOQjBxRkFTRFhvS0RhSzdOR29rbGJkYmRGbGcyUTZZPQ==");
      MainPage = new AppShell();
   }
}
