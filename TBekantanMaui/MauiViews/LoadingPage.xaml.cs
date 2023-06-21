namespace TBekantanMaui.MauiViews;

public partial class LoadingPage : ContentPage
{
	public LoadingPage()
	{
		InitializeComponent();
	}

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        if (await isAuthenticated()) // isAuthenticated()) //await isAuthenticated())
        {
            await Shell.Current.GoToAsync("///home");
        }
        else
        {
            await Shell.Current.GoToAsync($"prelogin");
        }
        base.OnNavigatedTo(args);
    }

    async Task<bool> isAuthenticated()
    {
        //Random rnd = new Random();
        //await Task.Delay(rnd.Next(400,2500));
        if (Preferences.ContainsKey("hasAuth"))
        {
            bool hasAuth = Preferences.Get("hasAuth", false);
            return hasAuth;
        }
        return false;
    }


}