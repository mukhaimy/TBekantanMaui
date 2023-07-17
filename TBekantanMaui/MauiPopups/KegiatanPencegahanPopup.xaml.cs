using CommunityToolkit.Maui.Views;


namespace TBekantanMaui.MauiPopups;

// http://bekantan.kalsel.polri.go.id/bekantan-api/api/v1/lapor/jenisKegiatan?id_kegiatan=2
public partial class KegiatanPencegahanPopup : Popup
{
	public KegiatanPencegahanPopup()
	{
		InitializeComponent();		
	}

    void OnYesButtonClicked(object? sender, EventArgs e)
    {
        //TanggalAwal = dtpTanggalAwal.Date;
        //TanggalAkhir = dtpTanggalAkhir.Date;
        //if (cmbProvinsi.SelectedValue != null)
        //{
        //    Provinsi = cmbProvinsi.SelectedValue.ToString();
        //}
        //else
        //{
        //    Provinsi = string.Empty;
        //}

        Close(true);
    }

    void OnNoButtonClicked(object? sender, EventArgs e) => Close(false);


}