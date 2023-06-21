namespace TBekantanMaui.MauiViews;

public partial class ChildHaloPolisiPage : ContentPage
{
   // https://learn.microsoft.com/en-us/dotnet/maui/user-interface/controls/refreshview

   public ChildHaloPolisiPage()
   {
      InitializeComponent();

      listView.Loaded += ListView_Loaded;
      
   }

   private void ListView_Loaded(object sender, Syncfusion.Maui.ListView.ListViewLoadedEventArgs e)
   {
      busyIndicator.IsRunning = true;
      busyIndicator.IsVisible = true;
      var mainData = Services.BasicBekantanApiQuery.PostHeloPolisi().GetAwaiter().GetResult();
      listView.ItemsSource = mainData.data;
      busyIndicator.IsRunning = false;
      busyIndicator.IsVisible = false;
   }
}