using TBekantanMaui.Services;
using TBekantanMaui.WApiModels;


namespace TBekantanMaui.MauiViews;

// https://www.youtube.com/watch?v=ozNm46JDL78
// https://nominatim.openstreetmap.org/reverse?format=json&lat=-3.3128673112679334&lon=114.59699816816611

public partial class ChildLaporKegiatanBekantanPage : ContentPage
{
    private UploadImage _uploadImage { get; set; }
    private Models.ImageFile _uploadImageFile;
    Location currLocation = null;
    string currAddress = string.Empty;

    private bool isBasePhoto = true;


    public ChildLaporKegiatanBekantanPage()
	{
		InitializeComponent();

        _uploadImage = new UploadImage();
        this.Loaded += ChildLaporKegiatanBekantanPage_Loaded;
        this.cmbKategoriKegiatan.SelectionChanged += CmbKategoriKegiatan_SelectionChanged;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        Services.Maps.UserPositionService userPositionService = new Services.Maps.UserPositionService();
        currLocation = await userPositionService.GetCurrentLocation();
        currAddress = await userPositionService.GetLocationName(currLocation);
    }

    private void ChildLaporKegiatanBekantanPage_Loaded(object sender, EventArgs e)
    {
        // cmbKategoriKegiatan.ItemsSource

        var kategoriKegiatan = MdlKategoriKegiatan.BasicsetNonRepresif(); // await Services.BasicBekantanApiQuery.PostKategoriKegiatan();
        cmbKategoriKegiatan.ItemsSource = kategoriKegiatan;
        cmbKategoriKegiatan.DisplayMemberPath = "kategori_kegiatan";
        cmbKategoriKegiatan.SelectedValuePath = "id";

        
    }

    private async void CmbKategoriKegiatan_SelectionChanged(object sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
    {
        string id_kategori = cmbKategoriKegiatan.SelectedValue.ToString();        
        if (id_kategori != "2")
        {
            var jenisKegiatan = await Services.BasicBekantanApiQuery.PostJenisKegiatan(id_kategori);
            cmbJenisKegiatan.ItemsSource = jenisKegiatan;
            cmbJenisKegiatan.DisplayMemberPath = "jenis_kegiatan";
            cmbJenisKegiatan.SelectedValuePath = "id";
        }
        else
        {
            var jenisKegiatan = MdlJenisKegiatanBasic.BasicsetLaporPencegahan(); // await Services.BasicBekantanApiQuery.PostJenisKegiatan(id_kategori);
            cmbJenisKegiatan.ItemsSource = jenisKegiatan;
            cmbJenisKegiatan.DisplayMemberPath = "jenis_kegiatan";
            cmbJenisKegiatan.SelectedValuePath = "id";
        }
        
    }


    #region Get Location and Address
    //private static async Task<string> BasicGetStringAsync(string baseAddress, string path)
    //{
    //    using (var client = new HttpClient())
    //    {
    //        client.BaseAddress = new Uri(baseAddress);
    //        var responseTask = client.GetAsync(path);
    //        responseTask.Wait();

    //        var result = responseTask.Result;
    //        if (result.IsSuccessStatusCode)
    //        {
    //            var readTask = await result.Content.ReadAsStringAsync();
    //            return readTask;
    //        }
    //    }
    //    return string.Empty;
    //}

    //private static async Task<string> BasicPostStringAsync(string baseAddress, string path, HttpContent obj_parameter)
    //{
    //    using (var client = new HttpClient())
    //    {
    //        client.BaseAddress = new Uri(baseAddress);
    //        var responseTask = client.PostAsync(path, obj_parameter);
    //        responseTask.Wait();

    //        var result = responseTask.Result;
    //        if (result.IsSuccessStatusCode)
    //        {
    //            var readTask = await result.Content.ReadAsStringAsync();
    //            return readTask;
    //        }
    //    }
    //    return string.Empty;
    //}


    //private CancellationTokenSource _cancelTokenSource;
    //private bool _isCheckingLocation;

    //public async Task<Location> GetCurrentLocation()
    //{
    //    try
    //    {
    //        _isCheckingLocation = true;

    //        GeolocationRequest request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));

    //        _cancelTokenSource = new CancellationTokenSource();

    //        Location location = await Geolocation.Default.GetLocationAsync(request, _cancelTokenSource.Token);

    //        if (location != null)
    //            Console.WriteLine($"Latitude: {location.Latitude}, Longitude: {location.Longitude}, Altitude: {location.Altitude}");

    //        _isCheckingLocation = false;

    //        return location;
    //    }
    //    // Catch one of the following exceptions:
    //    //   FeatureNotSupportedException
    //    //   FeatureNotEnabledException
    //    //   PermissionException
    //    catch (Exception ex)
    //    {
    //        // Unable to get location
    //        Console.WriteLine("ERR: " + ex.Message);
    //        _isCheckingLocation = false;
    //        return null;
    //    }

    //}

    //public void CancelRequest()
    //{
    //    if (_isCheckingLocation && _cancelTokenSource != null && _cancelTokenSource.IsCancellationRequested == false)
    //        _cancelTokenSource.Cancel();
    //}


    #endregion

    #region Button
    // await Shell.Current.GoToAsync("..", true);
    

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
        InputSaveKegiatan inputSaveKegiatan = MakeSaveKegiatan();

        var hasilQueryWeb = await Services.LaporKegiatanApiQuery.PostSaveKegiatan(inputSaveKegiatan);
        if(hasilQueryWeb != null && hasilQueryWeb.status) 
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
        
        int id_kegiatan = 0;
        int.TryParse(cmbKategoriKegiatan.SelectedValue.ToString(), out id_kegiatan);
        hsl.id_kegiatan = id_kegiatan;

        int id_jenis_kegiatan = 0;
        int.TryParse(cmbJenisKegiatan.SelectedValue.ToString(), out id_jenis_kegiatan);
        hsl.id_jenis_kegiatan = id_jenis_kegiatan;

        hsl.keterangan = txtKeterangan.Text;
        hsl.foto = _uploadImageFile.byteBase64;

        #region cari posisi dan alamat
        //Services.Maps.UserPositionService userPositionService = new Services.Maps.UserPositionService();
        //currLocation = await userPositionService.GetCurrentLocation();
        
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
        #region Kegiatan
        string id_kegiatan_str = cmbKategoriKegiatan.SelectedValue.ToString();
        int id_kegiatan = 0;
        if (!int.TryParse(id_kegiatan_str, out id_kegiatan))
        {
            return false;
        }
        if (id_kegiatan <= 0)
        {
            return false;
        }
        #endregion

        #region Jenis Kegiatan
        string id_jenis_kegiatan_str = cmbJenisKegiatan.SelectedValue.ToString();
        int id_jenis_kegiatan = 0;
        if (!int.TryParse(id_jenis_kegiatan_str, out id_jenis_kegiatan))
        {
            return false;

        }
        if (id_jenis_kegiatan <= 0)
        {
            return false;
        }
        #endregion

        #region Keterangan
        if (string.IsNullOrEmpty( txtKeterangan.Text))
        {
            return false;
        }
        #endregion
        // ===========================

        return true;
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
            //imgFoto.Source = ImageSource.FromStream(() => imgFinalStream);
            isBasePhoto = false;

            var imagefile = _uploadImage.UploadFromStream(imgFinalStream, img.ContentType, img.FileName);
            _uploadImageFile = imagefile;

            // imgFoto.Source = ImageSourceFromByte64String(_uploadImageFile.byteBase64);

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