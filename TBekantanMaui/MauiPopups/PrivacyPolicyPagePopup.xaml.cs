using CommunityToolkit.Maui.Views;

namespace TBekantanMaui.MauiPopups;

public partial class PrivacyPolicyPopup : Popup
{
    bool isEnglish = true;

	public PrivacyPolicyPopup()
	{
		InitializeComponent();
	}

    private void btnChangeLanguage_Clicked(object sender, EventArgs e)
    {
        isEnglish = !isEnglish;
        if (isEnglish)
        {
            wvEnglish.IsVisible = true;
            wvBahasa.IsVisible = false;
            btnChangeLanguage.Text = "Bahasa Indonesia";

        }
        else
        {
            wvEnglish.IsVisible = false;
            wvBahasa.IsVisible = true;
            btnChangeLanguage.Text = "English";
        }
    }

    void OnYesButtonClicked(object? sender, EventArgs e) => Close(true);
}