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
        bool isPetugas = Preferences.Get("is_petugas", false);
        if (isPetugas)
        {
            imgIconMasyarakat.IsVisible = false;
            imgIconPetugas.IsVisible = true;
        }
        else
        {
            imgIconMasyarakat.IsVisible = true;
            imgIconPetugas.IsVisible = false;
        }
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
        var popup = new MauiPopups.PrivacyPolicyPopup();
        var result = await this.ShowPopupAsync(popup);
    }

}