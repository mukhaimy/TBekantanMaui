namespace TBekantanMaui.MauiViews;

public partial class ChildHaloPolisiPage : ContentPage
{
    // https://learn.microsoft.com/en-us/dotnet/maui/user-interface/controls/refreshview

    public ChildHaloPolisiPage()
	{
		InitializeComponent();

        var mainData = Services.BasicBekantanApiQuery.PostHeloPolisi().GetAwaiter().GetResult();
        listviewMain.ItemsSource = mainData.data;
    }
}