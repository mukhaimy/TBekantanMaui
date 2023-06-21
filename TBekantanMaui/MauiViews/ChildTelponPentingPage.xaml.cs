namespace TBekantanMaui.MauiViews;

public partial class ChildTelponPentingPage : ContentPage
{
   // https://learn.microsoft.com/id-id/dotnet/maui/user-interface/controls/listview
   // https://support.syncfusion.com/kb/article/12161/how-to-show-the-busy-indicator-while-loading-the-net-maui-listview-sflistview
   public ChildTelponPentingPage()
   {
      InitializeComponent();

      //busyIndicator.IsRunning = true;
      //var mainData = Services.BasicBekantanApiQuery.PostTelponPenting().GetAwaiter().GetResult();
      //listView.ItemsSource = mainData.data;
      //busyIndicator.IsRunning = false;
      listView.Loaded += ListView_Loaded;
   }

   private void ListView_Loaded(object sender, Syncfusion.Maui.ListView.ListViewLoadedEventArgs e)
   {
      busyIndicator.IsRunning = true;
      busyIndicator.IsVisible = true;
      var mainData = Services.BasicBekantanApiQuery.PostTelponPenting().GetAwaiter().GetResult();
      listView.ItemsSource = mainData.data;
      busyIndicator.IsRunning = false;
      busyIndicator.IsVisible = false;
   }
}