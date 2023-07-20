using System.Collections.ObjectModel;
using TBekantanMaui.WApiModels;

namespace TBekantanMaui.MauiViews;

public partial class SectionLaporanMasyarakatPage : ContentPage
{
    ObservableCollection<MdlTimelineApiMasyarakat> _listviewData = new ObservableCollection<MdlTimelineApiMasyarakat>();
    int _jumlahDataBerikutnya = 6;
    int _index = 0;
    bool _isDataTerakhir = false;
    long _idUser = 80254;
    int? _idKota = null;

    public SectionLaporanMasyarakatPage()
	{
		InitializeComponent();
        long _idUser = Preferences.Get("id_user", (long)80254);

    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadData();


        listView.ItemsSource = _listviewData;
        listView.RefreshItem(_index, -1, true);
    }

    private async void LoadData()
    {
        if (_isDataTerakhir)
        {
            return;
        }

        btnLoadMore.IsEnabled = false;
        // busyIndicator.IsVisible = true;
        // busyIndicator.IsRunning = true;

        var mainData = await Services.BasicBekantanApiQuery
            .PostTimelineApiMasyarakat(_idUser, _idKota, _index);

        string imgServerPath = "http://bekantan.kalsel.polri.go.id/bekantan-admin/public/";
        foreach (var item in mainData.data)
        {
            item.foto = imgServerPath + item.foto;
            _listviewData.Add(item);
        }

        btnLoadMore.IsEnabled = true;
        if (mainData.data.Length < _jumlahDataBerikutnya)
        {
            _isDataTerakhir = true;
            btnLoadMore.IsEnabled = false;
            btnLoadMore.Text = "Tidak ada berita lainnya";
        }
        else
        {
            _index += _jumlahDataBerikutnya;
        }

    }

    private void btnLoadMore_Clicked(object sender, EventArgs e)
    {
        LoadData();

        listView.ItemsSource = _listviewData;
        // listView.RefreshItem(_index, -1, true);
        listView.RefreshItem();

    }
}