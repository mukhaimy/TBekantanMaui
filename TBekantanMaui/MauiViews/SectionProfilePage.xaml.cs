using CommunityToolkit.Maui.Views;

namespace TBekantanMaui.MauiViews;

public partial class SectionProfilePage : ContentPage
{
	public SectionProfilePage()
	{
		InitializeComponent();

        
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();

        string nama = Preferences.Get("nama_person", "?");
        lblNama.Text = nama;
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        if (await DisplayAlert("Are you sure?", "You will be logged out.", "Yes", "No"))
        {
            //Preferences.Set("hasAuth", false);
            //Preferences.Set("username", string.Empty);
            //Preferences.Set("nama_person", string.Empty);
            //Preferences.Set("id_user", -1);
            Preferences.Clear();

            await Shell.Current.GoToAsync("///prelogin");
        }
    }

    private async void btnPrivacyPolicy_Clicked(object sender, EventArgs e)
    {
        var popup = new MauiPopups.PopupPrivacyPolicyPage();
        var result = await this.ShowPopupAsync(popup);
    }

}