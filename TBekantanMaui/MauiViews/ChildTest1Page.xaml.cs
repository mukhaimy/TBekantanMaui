using TBekantanMaui.Services;

namespace TBekantanMaui.MauiViews;

public partial class ChildTest1Page : ContentPage
{
    public ChildTest1Page()
    {
        InitializeComponent();
    }

    private async void btnRun_Clicked(object sender, EventArgs e)
    {
        // T1();
        UploadImage _uploadImage = new UploadImage();
        Models.ImageFile _uploadImageFile;

        var img = await _uploadImage.OpenMediaPickerAsync();

        var imagefile = await _uploadImage.Upload(img);
        _uploadImageFile = imagefile;
        // _uploadImageFile.byteBase64

        entryResult.Text = imagefile.byteBase64;
    }


    private void T1()
    {
        string hsl = Services.BasicBekantanApiQuery.PostDeviceId("92040570-A1").GetAwaiter().GetResult();
        if (string.IsNullOrEmpty(hsl))
        {
            lblResult.Text = "TIDAK DITEMUKAN";
        }
        else
        {
            lblResult.Text = "Dev:" + hsl;
        }

    }

    //private async void T2()
    //{
     
    //}
}