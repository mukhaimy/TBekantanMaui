namespace TBekantanMaui.MauiViews;

public partial class SectionLaporanMasyarakatPage : ContentPage
{
	public SectionLaporanMasyarakatPage()
	{
		InitializeComponent();

        this.Loaded += SectionLaporanMasyarakatPage_Loaded;
	}

    private void SectionLaporanMasyarakatPage_Loaded(object sender, EventArgs e)
    {
        LoadData();
    }

    private void LoadData()
    {
        busyIndicator.IsVisible = true;
        busyIndicator.IsRunning = true;
        listView.IsVisible = false;

        var mainData = Services.BasicBekantanApiQuery
            .PostTimelineApiMasyarakat(80254, null, null)
            .GetAwaiter().GetResult();

        string imgServerPath = "http://bekantan.kalsel.polri.go.id/bekantan-admin/public/";
        foreach (var item in mainData.data)
        {
            item.foto = imgServerPath + item.foto;
        }
        listView.ItemsSource = mainData.data;
        
        listView.IsVisible = true;
        busyIndicator.IsVisible = false;
        busyIndicator.IsRunning = false;

    }
}