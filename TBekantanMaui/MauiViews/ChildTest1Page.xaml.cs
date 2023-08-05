using TBekantanMaui.Services;
using SkiaSharp;


namespace TBekantanMaui.MauiViews;

public partial class ChildTest1Page : ContentPage
{
    Location currLocation = null;
    string currAddress = string.Empty;

    public ChildTest1Page()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        Services.Maps.UserPositionService userPositionService = new Services.Maps.UserPositionService();
        currLocation = await userPositionService.GetCurrentLocation();
        currAddress = await userPositionService.GetLocationName(currLocation);
        lblCaptionText.Text = "Lng: " + currLocation.Longitude.ToString() + "  Lat: " + currLocation.Latitude.ToString();
    }

    private async void btnRun_Clicked(object sender, EventArgs e)
    {
        btnRun.IsEnabled = false;
        try
        {
            UploadImage _uploadImage = new UploadImage();
            var img = await _uploadImage.CapturePhotoAsync();
            if (img == null)
            {
                return;
            }

            // string captionText = ;

            Services.Maps.UserPositionService userPositionService = new Services.Maps.UserPositionService();
            string captionText = userPositionService.CreateCaptionText(currLocation, currAddress);
            DateTime startTime = DateTime.Now;
            var imgFinalStream = await _uploadImage.ProcessLocationText(img, captionText);
            var spanTime = DateTime.Now - startTime;

            imgFoto.Source = ImageSource.FromStream(() => imgFinalStream);
            lblStatus.Text = "Waktu kerja = " + spanTime.TotalSeconds.ToString();
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERR: " + ex.Message);
        }
        finally
        {
            btnRun.IsEnabled = true;
        }

    }


    //private void T3()
    //{
    //    btnRun.IsEnabled = false;
    //    UploadImage _uploadImage = new UploadImage();
    //    // Models.ImageFile _uploadImageFile;

    //    var img = await _uploadImage.CapturePhotoAsync();
    //    System.IO.Stream imgStream = await img.OpenReadAsync();
    //    // imgFoto.Source = ImageSource.FromStream(() => imgStream);

    //    // Start timer;
    //    DateTime startTime = DateTime.Now;

    //    // SKBitmap originalBitmap = SKBitmap. //.Decode("path_to_your_image.jpg");
    //    SKBitmap originalBitmap;
    //    using (SKManagedStream skStream = new SKManagedStream(imgStream))
    //    {
    //        originalBitmap = SKBitmap.Decode(skStream);
    //    }
    //    int newHeight = 700; // The new height for the resized image
    //    double ratio = (double)newHeight / originalBitmap.Height;
    //    double newdWidth = originalBitmap.Width * ratio;
    //    int newWidth = (int)newdWidth; // The new width for the resized image

    //    SKBitmap editedBitmap = originalBitmap.Resize(new SKImageInfo(newWidth, newHeight), SKFilterQuality.High);
    //    // Console.WriteLine("***** gambar di resized");
    //    // originalBitmap.Resize(new SKImageInfo(newWidth, newHeight), SKBitmapResizeMethod.Lanczos3);


    //    // //--- KODE kalau mau simpan ke file
    //    //using (var image = SKImage.FromBitmap(editedBitmap))
    //    //using (var data = image.Encode())
    //    //using (var stream = File.OpenWrite("path_to_resized_image.jpg"))
    //    //{
    //    //    data.SaveTo(stream);
    //    //}

    //    // // --- Tambahkan Text dan Backgroud hitam
    //    string text = "Hello World";

    //    using (SKCanvas canvas = new SKCanvas(editedBitmap))
    //    {
    //        // Console.WriteLine("***** BUAT TULISAN");
    //        #region Buat box hitam
    //        SKPaint blackPaint = new SKPaint { Color = SKColors.Black };
    //        canvas.DrawRect(0, 600, newWidth, 100, blackPaint);
    //        #endregion

    //        #region Tambah Tulisan

    //        // Define the text properties
    //        SKFont font = new SKFont(SKTypeface.Default);
    //        SKPaint paint = new SKPaint
    //        {
    //            Color = SKColors.White,
    //            TextSize = 30
    //        };

    //        // Define the position for the text
    //        SKPoint position = new SKPoint(50, 650);

    //        // Add the text to the image
    //        canvas.DrawText(text, position, paint);

    //        #endregion

    //    }

    //    MemoryStream finalImgStream = new MemoryStream();
    //    using (SKData encodedData = editedBitmap.Encode(SKEncodedImageFormat.Jpeg, 95))
    //    {
    //        encodedData.SaveTo(finalImgStream);
    //        finalImgStream.Position = 0;
    //    }

    //    // Console.WriteLine("***** gambar di save");
    //    imgFoto.Source = ImageSource.FromStream(() => finalImgStream);

    //    //var imagefile = await _uploadImage.Upload(img);
    //    //_uploadImageFile = imagefile;
    //    // _uploadImageFile.byteBase64

    //    var spanTime = DateTime.Now - startTime;
    //    lblStatus.Text = "Waktu kerja = " + spanTime.TotalSeconds.ToString();

    //    btnRun.IsEnabled = true;
    //}

    //private void T1()
    //{
    //    string hsl = Services.BasicBekantanApiQuery.PostDeviceId("92040570-A1").GetAwaiter().GetResult();
    //    if (string.IsNullOrEmpty(hsl))
    //    {
    //        lblResult.Text = "TIDAK DITEMUKAN";
    //    }
    //    else
    //    {
    //        lblResult.Text = "Dev:" + hsl;
    //    }

    //}

    //private async void T2()
    //{

    //}
}