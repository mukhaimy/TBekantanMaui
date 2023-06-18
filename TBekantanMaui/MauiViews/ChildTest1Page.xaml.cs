namespace TBekantanMaui.MauiViews;

public partial class ChildTest1Page : ContentPage
{
	public ChildTest1Page()
	{
		InitializeComponent();
	}

    private void btnRun_Clicked(object sender, EventArgs e)
    {
        string hsl = Services.BasicBekantanApiQuery.PostDeviceId("92040570-A1").GetAwaiter().GetResult();
        if (string.IsNullOrEmpty(hsl))
        {
            lblResult.Text = "TIDAK DITEMUKAN";
        }
        else
        {
            lblResult.Text = "Dev:" + hsl;
        }
        
    }
}