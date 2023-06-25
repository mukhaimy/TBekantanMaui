namespace TBekantanMaui.MauiViews;

public partial class ChildHaloPolisiPage : ContentPage
{
   // https://learn.microsoft.com/en-us/dotnet/maui/user-interface/controls/refreshview

   public ChildHaloPolisiPage()
   {
      InitializeComponent();

      listView.Loaded += ListView_Loaded;
      
   }

   private async void ListView_Loaded(object sender, Syncfusion.Maui.ListView.ListViewLoadedEventArgs e)
   {
      busyIndicator.IsRunning = true;
      busyIndicator.IsVisible = true;
      var mainData = await Services.BasicBekantanApiQuery.PostHeloPolisi();
      listView.ItemsSource = mainData.data;
      busyIndicator.IsRunning = false;
      busyIndicator.IsVisible = false;
   }
}