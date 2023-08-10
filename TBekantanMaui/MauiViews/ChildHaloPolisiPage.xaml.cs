using CommunityToolkit.Maui.Core.Extensions;
using TBekantanMaui.WApiModels;

namespace TBekantanMaui.MauiViews;

public partial class ChildHaloPolisiPage : ContentPage
{
    // https://learn.microsoft.com/en-us/dotnet/maui/user-interface/controls/refreshview
    ObjHeloPolisi mainData = new ObjHeloPolisi();

    public ChildHaloPolisiPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        busyIndicator.IsRunning = true;
        busyIndicator.IsVisible = true;
        var mainData = await Services.BasicBekantanApiQuery.PostHeloPolisi();
        listView.ItemsSource = mainData.data.OrderBy(x => x.nama).ToObservableCollection();
        busyIndicator.IsRunning = false;
        busyIndicator.IsVisible = false;
    }
    

    private async void listView_ItemTapped(object sender, Syncfusion.Maui.ListView.ItemTappedEventArgs e)
    {
        var x = (MdlHeloPolisi)e.DataItem;
        bool isHubungi = await DisplayAlert(x.nama, $"Hubungi {x.nama} melalui telpon {x.telp} ?", "OK", "Batal");
        if (isHubungi)
        {
            if (PhoneDialer.Default.IsSupported)
            {
                PhoneDialer.Default.Open(x.telp);
            }
        }
    }
}