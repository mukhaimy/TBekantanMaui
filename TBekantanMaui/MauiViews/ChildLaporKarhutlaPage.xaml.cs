using TBekantanMaui.Services;
using TBekantanMaui.WApiModels;

namespace TBekantanMaui.MauiViews;

public partial class ChildLaporKarhutlaPage : ContentPage
{
    private UploadImage _uploadImage { get; set; }
    private Models.ImageFile _uploadImageFile;
    Location currLocation = null;
    string currAddress = string.Empty;

    private bool isBasePhoto = true;


    public ChildLaporKarhutlaPage()
	{
		InitializeComponent();

        _uploadImage = new UploadImage();
        // this.Loaded += ChildLaporKarthutlaPage_Loaded;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        Services.Maps.UserPositionService userPositionService = new Services.Maps.UserPositionService();
        currLocation = await userPositionService.GetCurrentLocation();
        currAddress = await userPositionService.GetLocationName(currLocation);
    }

    

    #region Button
    // await Shell.Current.GoToAsync("..", true);
    // await Shell.Current.GoToAsync("../../home", true);

    private async void btnSubmit_Clicked(object sender, EventArgs e)
    {
        if (isBasePhoto)
        {
            await DisplayAlert("Pilih Foto", "Silakan pilih foto kegiatan", "OK");
            return;
        }
        
        btnSubmit.IsEnabled = false;
        InputSaveKegiatan inputSaveKegiatan = MakeSaveKegiatan();

        var hasilQueryWeb = await Services.LaporKegiatanApiQuery.PostSaveKegiatan(inputSaveKegiatan);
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

    private InputSaveKegiatan MakeSaveKegiatan()
    {
        InputSaveKegiatan hsl = new InputSaveKegiatan();
        long nol_val = 0;
        hsl.id_user = Preferences.Get("id_user", nol_val);

        hsl.id_kegiatan = 6; //id_kegiatan;

        hsl.id_jenis_kegiatan = 18; // id_jenis_kegiatan;

        hsl.keterangan = txtKeterangan.Text;
        hsl.foto = _uploadImageFile.byteBase64;

        #region cari posisi dan alamat
        // Services.Maps.UserPositionService userPositionService = new Services.Maps.UserPositionService();
        // currLocation = await userPositionService.GetCurrentLocation();

        if (currLocation != null)
        {
           //  currAddress = await userPositionService.GetLocationName(currLocation);
            hsl.lat = currLocation.Latitude;
            hsl.lng = currLocation.Longitude;
            hsl.alamat = currAddress;
        }

        #endregion

        return hsl;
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
        isBasePhoto = false;
    }

    private async void btnTakePicture_Clicked(object sender, EventArgs e)
    {
        btnTakePicture.IsEnabled = false;
        btnSubmit.IsEnabled = false;
        busyIndicator.IsRunning = true;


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
            busyIndicator.IsRunning = false;
            btnTakePicture.IsEnabled = true;
            btnSubmit.IsEnabled = true;
        }
        
    }

    private ImageSource ImageSourceFromByte64String(string imgstring)
    {
        // Convert the Base64 string to a byte array
        byte[] byteArray = Convert.FromBase64String(imgstring);

        // Create a Stream from the byte array
        using (var stream = new MemoryStream(byteArray))
        {
            // Load the Image from the Stream
            var imageSource = ImageSource.FromStream(() => stream);

            return imageSource;
        }
    }

    #endregion



}