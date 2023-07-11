using CommunityToolkit.Maui.Views;

namespace TBekantanMaui.MauiPopups;

public partial class PopupPrivacyPolicyPage : Popup
{
    bool isEnglish = true;

	public PopupPrivacyPolicyPage()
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