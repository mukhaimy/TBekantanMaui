namespace TBekantanMaui.MauiViews;

public partial class SectionProfilePage : ContentPage
{
	public SectionProfilePage()
	{
		InitializeComponent();
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
        if (await DisplayAlert("Are you sure?", "You will be logged out.", "Yes", "No"))
        {
            Preferences.Set("hasAuth", false);
            await Shell.Current.GoToAsync("///prelogin");
        }
    }
}