using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Syncfusion.Maui.Core;
using System.Collections.ObjectModel;
using TBekantanMaui.WApiModels;

namespace TBekantanMaui.MauiViews;

public partial class SectionLaporanPetugasPage : ContentPage
{
    ObservableCollection<MdlTimelineApiMasyarakat> _listviewData = new ObservableCollection<MdlTimelineApiMasyarakat>();
    int _jumlahDataBerikutnya = 6;
    int _index = 0;
    bool _isDataTerakhir = false;
    long _idUser = 73911;
    int? _idKota = null;

    public SectionLaporanPetugasPage()
    {
        InitializeComponent();
        _idUser = Preferences.Get("id_user", (long)73911);

        // listView.FooterTemplate
        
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

        // listView.IsVisible = false;

        var mainData = await Services.BasicBekantanApiQuery
        .PostTimelineApiPetugas(_idUser, _idKota, _index);

        string imgServerPath = "http://bekantan.kalsel.polri.go.id/bekantan-admin/public/";
        foreach (var item in mainData.data)
        {
            item.foto = imgServerPath + item.foto;
            _listviewData.Add(item);
        }
        // _listviewData.AddRange(mainData.data);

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

        
        // listView.IsVisible = true;        

        // busyIndicator.IsVisible = false;
        // busyIndicator.IsRunning = false;

    }

    private void btnLoadMore_Clicked(object sender, EventArgs e)
    {
        LoadData();

        listView.ItemsSource = _listviewData;
        // listView.RefreshItem(_index, -1, true);
        listView.RefreshItem();

    }
}