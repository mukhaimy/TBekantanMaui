namespace TBekantanMaui;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

        Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MjQxMDA3OEAzMjMxMmUzMDJlMzBmbmJpVUJRMUFRenltOWRDVjhwTGFnNmV1NkY4YjdTVmx3ZU1MR3cyOThrPQ==");
        MainPage = new AppShell();
	}
}
