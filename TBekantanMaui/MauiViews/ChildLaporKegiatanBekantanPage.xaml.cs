using TBekantanMaui.Services;

namespace TBekantanMaui.MauiViews;

// https://www.youtube.com/watch?v=ozNm46JDL78
// https://nominatim.openstreetmap.org/reverse?format=json&lat=-3.3128673112679334&lon=114.59699816816611

public partial class ChildLaporKegiatanBekantanPage : ContentPage
{
    private UploadImage _uploadImage { get; set; }
    private Models.ImageFile _uploadImageFile;

    private bool isBasePhoto = true;

    public ChildLaporKegiatanBekantanPage()
	{
		InitializeComponent();

        _uploadImage = new UploadImage();
        this.Loaded += ChildLaporKegiatanBekantanPage_Loaded;
        this.cmbKategoriKegiatan.SelectionChanged += CmbKategoriKegiatan_SelectionChanged;
	}

    private void ChildLaporKegiatanBekantanPage_Loaded(object sender, EventArgs e)
    {
        // cmbKategoriKegiatan.ItemsSource

        var kategoriKegiatan = Services.BasicBekantanApiQuery.PostKategoriKegiatan().GetAwaiter().GetResult();
        cmbKategoriKegiatan.ItemsSource = kategoriKegiatan;
        cmbKategoriKegiatan.DisplayMemberPath = "kategori_kegiatan";
        cmbKategoriKegiatan.SelectedValuePath = "id";

    }

    private void CmbKategoriKegiatan_SelectionChanged(object sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
    {
        string id_kategori = cmbKategoriKegiatan.SelectedValue.ToString();
        var jenisKegiatan = Services.BasicBekantanApiQuery.PostJenisKegiatan(id_kategori).GetAwaiter().GetResult();
        cmbJenisKegiatan.ItemsSource = jenisKegiatan;
        cmbJenisKegiatan.DisplayMemberPath = "jenis_kegiatan";
        cmbJenisKegiatan.SelectedValuePath = "id";
    }

    #region Button

    private async void btnSubmit_Clicked(object sender, EventArgs e)
    {
        if (isBasePhoto)
        {
            await DisplayAlert("Pilih Foto", "Silakan pilih foto kegiatan", "OK");
            return;
        }


    }

    private async void btnBrowsePhoto_Clicked(object sender, EventArgs e)
    {
        var img = await _uploadImage.OpenMediaPickerAsync();

        var imagefile = await _uploadImage.Upload(img);
        _uploadImageFile = imagefile;
        // _uploadImageFile.byteBase64

        imgFoto.Source = ImageSource.FromStream(() =>
            _uploadImage.ByteArrayToStream(_uploadImage.Base64StringToByte(imagefile.byteBase64))
        );
    }

    private async void btnTakePicture_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Alert", "Belum Selesai", "OK");
    }

    #endregion


}