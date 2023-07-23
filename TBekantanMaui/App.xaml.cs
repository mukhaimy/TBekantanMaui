namespace TBekantanMaui;

public partial class App : Application
{
   public App()
   {
      InitializeComponent();

      Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MjU5NTc2OEAzMjMyMmUzMDJlMzBVRFZob240UFgvbTlkWndsRWRFY05TbmtMYm5oRThCMENjM2RSeHJsZnJvPQ==");
      MainPage = new AppShell();
   }
}
