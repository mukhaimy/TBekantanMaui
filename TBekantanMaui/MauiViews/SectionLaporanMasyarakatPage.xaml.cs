using System.Collections.ObjectModel;
using Microsoft.Maui.Graphics.Text;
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
        LoadFilterKota();

        listView.ItemsSource = _listviewData;
        listView.RefreshItem(_index, -1, true);

        this.cmbKota.SelectionChanged += CmbKota_SelectionChanged;
    }

    private async void LoadFilterKota()
    {
        var hsl = await Services.BasicBekantanApiQuery.GetKabupetenInKalsel();
        if (hsl == null) { return; }
        cmbKota.ItemsSource = hsl.data.OrderBy(x => x.urutan);
        cmbKota.DisplayMemberPath = "name";
        cmbKota.SelectedValuePath = "urutan";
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

        if (_index == 0)
        {
            _listviewData.Clear();
        }

        var mainData = await Services.BasicBekantanApiQuery.PostTimelineApiMasyarakat(_idUser, _idKota, _index);

        string imgServerPath = GlobalValue.ImgServerPath; // "http://bekantan.kalsel.polri.go.id/bekantan-admin/public/";
        foreach (var item in mainData.data)
        {            
            if (item.status_tindak_lanjut == 1)
            {
                item.tindakan = "SUDAH DITINDAK";
                item.tindakan_warna = Colors.DarkGreen;

            }
            else
            {
                item.tindakan = "BELUM DITINDAK";
                item.tindakan_warna = Colors.Maroon;
            }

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

    private void btnClearKota_Clicked(object sender, EventArgs e)
    {
        cmbKota.SelectedItem = null;
    }

    private void CmbKota_SelectionChanged(object sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
    {

        try
        {
            if (cmbKota.SelectedItem != null)
            {
                string id = cmbKota.SelectedValue.ToString();
                _isDataTerakhir = false;
                if (!string.IsNullOrEmpty(id))
                {
                    int idkota1;
                    if (int.TryParse(id, out idkota1))
                    {
                        _isDataTerakhir = false;
                        _idKota = idkota1;
                        _index = 0;
                        LoadData();
                        btnClearKota.IsVisible = true;
                    }
                }

            }
            else
            {
                _isDataTerakhir = false;
                _idKota = null;
                _index = 0;
                LoadData();
                btnClearKota.IsVisible = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("SELECTION ERR: " + ex.Message);
        }
    }


}