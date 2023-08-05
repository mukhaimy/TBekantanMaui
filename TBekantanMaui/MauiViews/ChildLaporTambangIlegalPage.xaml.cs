using Syncfusion.Maui.Core;
using System.Collections;
using TBekantanMaui.Services;
using TBekantanMaui.WApiModels;

namespace TBekantanMaui.MauiViews;

public partial class ChildLaporTambangIlegalPage : ContentPage
{
    private UploadImage _uploadImage { get; set; }
    private Models.ImageFile _uploadImageFile;
    Location currLocation = null;
    string currAddress = string.Empty;

    private bool isBasePhoto = true;


    public ChildLaporTambangIlegalPage()
    {
        InitializeComponent();

        _uploadImage = new UploadImage();        
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        Services.Maps.UserPositionService userPositionService = new Services.Maps.UserPositionService();
        currLocation = await userPositionService.GetCurrentLocation();
        currAddress = await userPositionService.GetLocationName(currLocation);
    }

    

    private void DemoInput()
    {
        txtJudul.Text = "Test Laporan Tambang Ilegal";
        txtDeskripsi.Text = "Test tambang pasir silica";        
        txtTempatKejadian.Text = "Sekitar soto sate pahlawan";
        
        txtDugaanPelaku.Text = "Dugaan Pelaku tambang silica";
        txtModusOperandi.Text = "Modus Operandi?";
        txtJumlahAlatDanLuas.Text = "200 meter persegi 3 alat berat";
    }

    //private ImageSource ImageSourceFromByte64String(string imgstring)
    //{
    //    // Convert the Base64 string to a byte array
    //    byte[] byteArray = Convert.FromBase64String(imgstring);

    //    // Create a Stream from the byte array
    //    using (var stream = new MemoryStream(byteArray))
    //    {
    //        // Load the Image from the Stream
    //        var imageSource = ImageSource.FromStream(() => stream);

    //        return imageSource;
    //    }
    //}

    private async void btnFoto_Clicked(object sender, EventArgs e)
    {
        btnFoto.IsEnabled = false;
        btnSubmit.IsEnabled = false;

        try
        {
            var img = await _uploadImage.CapturePhotoAsync();
            if (img == null)
            {
                return;
            }

            Services.Maps.UserPositionService userPositionService = new Services.Maps.UserPositionService();
            string captionText = userPositionService.CreateCaptionText(currLocation, currAddress);
            var imgFinalStream = await _uploadImage.ProcessLocationText(img, captionText);
            // imgFoto.Source = ImageSource.FromStream(() => imgFinalStream);
            isBasePhoto = false;

            var imagefile = _uploadImage.UploadFromStream(imgFinalStream, img.ContentType, img.FileName);
            _uploadImageFile = imagefile;

            string imgstring = _uploadImageFile.byteBase64;
            imgFoto.Source = ImageSource.FromStream(() => new MemoryStream(Convert.FromBase64String(imgstring)));

        }
        catch (Exception ex)
        {
            Console.WriteLine("ERR: " + ex.Message);
        }
        finally
        {
            btnFoto.IsEnabled = true;
            btnSubmit.IsEnabled = true;
        }
        

    }

    private async void btnSubmit_Clicked(object sender, EventArgs e)
    {
        if (isBasePhoto || _uploadImageFile == null || string.IsNullOrEmpty(_uploadImageFile.byteBase64))
        {
            await DisplayAlert("Pilih Foto", "Silakan pilih foto kegiatan", "OK");
            return;
        }
        if (!IsInputValid())
        {
            await DisplayAlert("Data Input", "Silakan isi data input dengan benar", "OK");
            return;
        }

        btnSubmit.IsEnabled = false;
        InputTambangIlegal input1 = await MakeTambangIlegal();

        var hasilQueryWeb = await Services.LaporKegiatanApiQuery.PostLaporanTambangIlegal(input1);
        if (hasilQueryWeb != null && hasilQueryWeb.status)
        {
            await DisplayAlert("SUKSES", "Submit data sukses!", "OK");
            await Shell.Current.GoToAsync("..", true);
            return;
        }
        else
        {
            await DisplayAlert("GAGAL", "Submit data GAGAL!", "OK");
            btnSubmit.IsEnabled = true;
        }
    }

    private async Task<InputTambangIlegal> MakeTambangIlegal()
    {
        InputTambangIlegal hsl = new InputTambangIlegal();
        long nol_val = 0;
        hsl.id_user = Preferences.Get("id_user", nol_val);
        hsl.judul = txtJudul.Text;
        hsl.deskripsi = txtDeskripsi.Text;
        hsl.tempat_kejadian = txtTempatKejadian.Text;
        hsl.dugaan_palaku = txtDugaanPelaku.Text;
        hsl.modus_operandi = txtModusOperandi.Text;
        hsl.jumlah_alat_luas_area = txtJumlahAlatDanLuas.Text;

        hsl.foto = _uploadImageFile.byteBase64;

        #region cari posisi dan alamat
        // Services.Maps.UserPositionService userPositionService = new Services.Maps.UserPositionService();
        // currLocation = await userPositionService.GetCurrentLocation();

        if (currLocation != null)
        {
            // currAddress = await userPositionService.GetLocationName(currLocation);
            hsl.lat = currLocation.Latitude;
            hsl.lng = currLocation.Longitude;
            hsl.alamat = currAddress;
        }

        #endregion

        return hsl;
    }

    private bool IsInputValid()
    {
        if (string.IsNullOrEmpty(txtJudul.Text))
        {
            return false;
        }

        if (string.IsNullOrEmpty(txtDeskripsi.Text))
        {
            return false;
        }

        if (string.IsNullOrEmpty(txtTempatKejadian.Text))
        {
            return false;
        }

        if (string.IsNullOrEmpty(txtDugaanPelaku.Text))
        {
            return false;
        }

        if (string.IsNullOrEmpty(txtModusOperandi.Text))
        {
            return false;
        }

        if (string.IsNullOrEmpty(txtJumlahAlatDanLuas.Text))
        {
            return false;
        }

        return true;
    }

}