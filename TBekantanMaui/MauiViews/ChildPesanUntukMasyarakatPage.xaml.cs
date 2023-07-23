using Syncfusion.Maui.Core;

namespace TBekantanMaui.MauiViews;

public partial class ChildPesanUntukMasyarakatPage : ContentPage
{
	public ChildPesanUntukMasyarakatPage()
	{
		InitializeComponent();

        // LoadData();        
    }
    
    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadData();
    }

    private async void LoadData()
    {
        busyIndicator.IsVisible = true;
        busyIndicator.IsRunning = true;
        listView.IsVisible = false;

        var mainData = await Services.BasicBekantanApiQuery.PostPesanUntukMasyarakat();
        listView.ItemsSource = mainData.data;
        // Task.Delay(2000).GetAwaiter().GetResult();
        
        listView.IsVisible = true;
        busyIndicator.IsVisible = false;
        busyIndicator.IsRunning = false;
        
    }
    
}