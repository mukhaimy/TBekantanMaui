using CommunityToolkit.Maui.Views;

namespace TBekantanMaui.MauiPopups;

public partial class MapQuestionPopup : Popup
{

	public MapQuestionPopup()
	{
		InitializeComponent();
	}

    

    void OnYesButtonClicked(object? sender, EventArgs e) => Close(true);
}