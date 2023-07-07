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
            vslEnglish.IsVisible = true;
            vslBahasa.IsVisible = false;
        }
        else
        {
            vslEnglish.IsVisible = false;
            vslBahasa.IsVisible = true;
        }
    }

    void OnYesButtonClicked(object? sender, EventArgs e) => Close(true);
}