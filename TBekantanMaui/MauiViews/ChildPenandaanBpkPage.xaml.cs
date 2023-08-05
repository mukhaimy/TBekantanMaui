using TBekantanMaui.Services;
using TBekantanMaui.WApiModels;
using Newtonsoft.Json;
using TBekantanMaui.WApiModels.nominatim;

namespace TBekantanMaui.MauiViews;

public partial class ChildPenandaanBpkPage : ContentPage
{
    private UploadImage _uploadImage { get; set; }
    private Models.ImageFile _uploadImageFile;
    Location currLocation = null;
    string currAddress = string.Empty;

    private bool isBasePhoto = true;

    public ChildPenandaanBpkPage()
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



    #region Button
    // await Shell.Current.GoToAsync("..");

    private async void btnSubmit_Clicked(object sender, EventArgs e)
    {
        if (isBasePhoto)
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
        InputPenadaanBpk input1 = MakeInputPenadaanBpk();

        var hasilQueryWeb = await Services.LaporKegiatanApiQuery.PostPenandaanBpk(input1);
        if (hasilQueryWeb != null && hasilQueryWeb.status)
        {
            await DisplayAlert("SUKSES", "Submit data sukses!", "OK");
            await Shell.Current.GoToAsync($"..", true);
            return;
        }
        else
        {
            await DisplayAlert("GAGAL", "Submit data GAGAL!", "OK");
            btnSubmit.IsEnabled = true;
        }

    }

    // private async Task<InputPenadaanBpk> MakeInputPenadaanBpk()
    private InputPenadaanBpk MakeInputPenadaanBpk()
    {
        InputPenadaanBpk hsl = new InputPenadaanBpk();
        long nol_val = 0;
        hsl.id_user = Preferences.Get("id_user", nol_val);
        hsl.nama_bpk = entryNama.Text;
        hsl.nomor_telp = entryTelpon.Text;
        hsl.penanggung_jawab = entryPenanggungJawab.Text;
        hsl.foto = _uploadImageFile.byteBase64;

        #region cari posisi dan alamat
        // string address1 = "Banjarmasin";
        // var location = await GetCurrentLocation();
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
        if (string.IsNullOrEmpty(entryNama.Text))
        {
            return false;
        }
        if (string.IsNullOrEmpty(entryTelpon.Text))
        {
            return false;
        }
        if (string.IsNullOrEmpty(entryPenanggungJawab.Text))
        {
            return false;
        }
        // ===========================

        return true;
    }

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

    #endregion



}