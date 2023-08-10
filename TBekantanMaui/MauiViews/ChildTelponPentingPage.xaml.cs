using CommunityToolkit.Maui.Core.Extensions;
using TBekantanMaui.WApiModels;

namespace TBekantanMaui.MauiViews;

public partial class ChildTelponPentingPage : ContentPage
{

    ObjTelponPenting mainData = new ObjTelponPenting();

    // https://learn.microsoft.com/id-id/dotnet/maui/user-interface/controls/listview
    // https://support.syncfusion.com/kb/article/12161/how-to-show-the-busy-indicator-while-loading-the-net-maui-listview-sflistview
    public ChildTelponPentingPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        busyIndicator.IsRunning = true;
        busyIndicator.IsVisible = true;
        mainData = await Services.BasicBekantanApiQuery.PostTelponPenting();
        listView.ItemsSource = mainData.data.OrderBy(x => x.nama).ToObservableCollection();
        busyIndicator.IsRunning = false;
        busyIndicator.IsVisible = false;
    }

    private async void listView_ItemTapped(object sender, Syncfusion.Maui.ListView.ItemTappedEventArgs e)
    {
        var x = (MdlTelponPenting)e.DataItem;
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