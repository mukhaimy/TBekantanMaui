//using TBekantanMaui.Services;
//using TBekantanMaui.WApiModels;
//using Newtonsoft.Json;
//using TBekantanMaui.WApiModels.nominatim;

//namespace TBekantanMaui.MauiViews;

//public partial class ChildLaporTambangIlegalPage : ContentPage
//{
//   private UploadImage _uploadImage { get; set; }
//   private Models.ImageFile _uploadImageFile;

//   private bool isBasePhoto = true;

//   public ChildLaporTambangIlegalPage()
//   {
//      InitializeComponent();

//      _uploadImage = new UploadImage();
//   }


//   #region Get Location and Address
//   private static async Task<string> BasicGetStringAsync(string baseAddress, string path)
//   {
//      using (var client = new HttpClient())
//      {
//         client.BaseAddress = new Uri(baseAddress);
//         var responseTask = client.GetAsync(path);
//         responseTask.Wait();

//         var result = responseTask.Result;
//         if (result.IsSuccessStatusCode)
//         {
//            var readTask = await result.Content.ReadAsStringAsync();
//            return readTask;
//         }
//      }
//      return string.Empty;
//   }

//   private static async Task<string> BasicPostStringAsync(string baseAddress, string path, HttpContent obj_parameter)
//   {
//      using (var client = new HttpClient())
//      {
//         client.BaseAddress = new Uri(baseAddress);
//         var responseTask = client.PostAsync(path, obj_parameter);
//         responseTask.Wait();

//         var result = responseTask.Result;
//         if (result.IsSuccessStatusCode)
//         {
//            var readTask = await result.Content.ReadAsStringAsync();
//            return readTask;
//         }
//      }
//      return string.Empty;
//   }


//   private CancellationTokenSource _cancelTokenSource;
//   private bool _isCheckingLocation;

//   public async Task<Location> GetCurrentLocation()
//   {
//      try
//      {
//         _isCheckingLocation = true;

//         GeolocationRequest request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));

//         _cancelTokenSource = new CancellationTokenSource();

//         Location location = await Geolocation.Default.GetLocationAsync(request, _cancelTokenSource.Token);

//         if (location != null)
//            Console.WriteLine($"Latitude: {location.Latitude}, Longitude: {location.Longitude}, Altitude: {location.Altitude}");

//         _isCheckingLocation = false;

//         return location;
//      }
//      // Catch one of the following exceptions:
//      //   FeatureNotSupportedException
//      //   FeatureNotEnabledException
//      //   PermissionException
//      catch (Exception ex)
//      {
//         // Unable to get location
//         Console.WriteLine("ERR: " + ex.Message);
//         _isCheckingLocation = false;
//         return null;
//      }

//   }

//   public void CancelRequest()
//   {
//      if (_isCheckingLocation && _cancelTokenSource != null && _cancelTokenSource.IsCancellationRequested == false)
//         _cancelTokenSource.Cancel();
//   }


//   #endregion

//   #region Button
//   // await Shell.Current.GoToAsync("..");

//   private async void btnSubmit_Clicked(object sender, EventArgs e)
//   {
//      if (isBasePhoto)
//      {
//         await DisplayAlert("Pilih Foto", "Silakan pilih foto kegiatan", "OK");
//         return;
//      }
//      if (!IsInputValid())
//      {
//         await DisplayAlert("Data Input", "Silakan isi data input dengan benar", "OK");
//         return;
//      }

//      btnSubmit.IsEnabled = false;
//      InputPenadaanBpk input1 = await MakeInputPenadaanBpk();

//      var hasilQueryWeb = await Services.LaporKegiatanApiQuery.PostPenandaanBpk(input1);
//      if (hasilQueryWeb != null && hasilQueryWeb.status)
//      {
//         await DisplayAlert("SUKSES", "Submit data sukses!", "OK");
//         await Shell.Current.GoToAsync($"../home");
//         return;
//      }
//      else
//      {
//         await DisplayAlert("GAGAL", "Submit data GAGAL!", "OK");
//         btnSubmit.IsEnabled = true;
//      }

//   }

//   private async Task<InputPenadaanBpk> MakeInputPenadaanBpk()
//   {
//      InputPenadaanBpk hsl = new InputPenadaanBpk();
//      long nol_val = 0;
//      hsl.id_user = Preferences.Get("id_user", nol_val);
//      hsl.nama_bpk = entryNama.Text;
//      hsl.nomor_telp = entryTelpon.Text;
//      hsl.penanggung_jawab = entryPenanggungJawab.Text;
//      hsl.foto = _uploadImageFile.byteBase64;

//      #region cari posisi dan alamat
//      string address1 = "Banjarmasin";
//      var location = await GetCurrentLocation();
//      if (location != null)
//      {

//         string parameters = $"reverse?format=json&lat={location.Latitude}&lon={location.Longitude}"
//             .Replace(',', '.');
//         string jsonResult = await BasicGetStringAsync("https://nominatim.openstreetmap.org/", parameters);
//         ObjGeolocationNominatim hslLocation = JsonConvert.DeserializeObject<ObjGeolocationNominatim>(jsonResult);

//         if (hsl != null)
//         {
//            address1 = hslLocation.display_name;
//         }
//      }

//      hsl.lat = location.Latitude;
//      hsl.lng = location.Longitude;
//      hsl.alamat = address1;
//      #endregion

//      return hsl;
//   }
      
//   private bool IsInputValid()
//   {
//      if (string.IsNullOrEmpty(entryNama.Text))
//      {
//         return false;
//      }
//      if (string.IsNullOrEmpty(entryTelpon.Text))
//      {
//         return false;
//      }
//      if (string.IsNullOrEmpty(entryPenanggungJawab.Text))
//      {
//         return false;
//      }
//      // ===========================

//      return true;
//   }

//   private async void btnFoto_Clicked(object sender, EventArgs e)
//   {
//      var img = await _uploadImage.CapturePhotoAsync();

//      var imagefile = await _uploadImage.Upload(img);
//      _uploadImageFile = imagefile;
//      // _uploadImageFile.byteBase64

//      imgFoto.Source = ImageSource.FromStream(() =>
//          _uploadImage.ByteArrayToStream(_uploadImage.Base64StringToByte(imagefile.byteBase64))
//      );
//      isBasePhoto = false;
//   }

//   #endregion



//}