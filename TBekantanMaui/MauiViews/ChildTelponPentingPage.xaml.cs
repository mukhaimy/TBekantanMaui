namespace TBekantanMaui.MauiViews;

public partial class ChildTelponPentingPage : ContentPage
{
    // https://learn.microsoft.com/id-id/dotnet/maui/user-interface/controls/listview
    // https://support.syncfusion.com/kb/article/12161/how-to-show-the-busy-indicator-while-loading-the-net-maui-listview-sflistview
    public ChildTelponPentingPage()
	{
		InitializeComponent();

		busyIndicator.IsRunning = true;
		var mainData = Services.BasicBekantanApiQuery.PostTelponPenting().GetAwaiter().GetResult();
		listView.ItemsSource = mainData.data;
        busyIndicator.IsRunning = false;
    }
}