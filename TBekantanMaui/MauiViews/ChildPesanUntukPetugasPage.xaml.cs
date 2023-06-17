using Syncfusion.Maui.Core;

namespace TBekantanMaui.MauiViews;

public partial class ChildPesanUntukPetugasPage : ContentPage
{
	public ChildPesanUntukPetugasPage()
	{
		InitializeComponent();

        // LoadData();        
    }
    
    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadData();
    }

    private void LoadData()
    {
        busyIndicator.IsVisible = true;
        busyIndicator.IsRunning = true;
        listView.IsVisible = false;

        var mainData = Services.BasicBekantanApiQuery.PostPesanUntukPetugas().GetAwaiter().GetResult();
        listView.ItemsSource = mainData.data;
        Task.Delay(2000).GetAwaiter().GetResult();
        
        listView.IsVisible = true;
        busyIndicator.IsVisible = false;
        busyIndicator.IsRunning = false;
        
    }
    
}