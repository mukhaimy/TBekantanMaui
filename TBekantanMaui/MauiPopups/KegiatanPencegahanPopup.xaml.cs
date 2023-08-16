using CommunityToolkit.Maui.Views;
using TBekantanMaui.WApiModels;

namespace TBekantanMaui.MauiPopups;

// http://bekantan.kalsel.polri.go.id/bekantan-api/api/v1/lapor/jenisKegiatan?id_kegiatan=2
public partial class KegiatanPencegahanPopup : Popup
{
    public DateTime TanggalAwal { get; set; }
    public DateTime TanggalAkhir { get; set; }
    public int IdJenisKegiatan { get; set; }

    // public KegiatanPencegahanPopup(MdlJenisKegiatan[] _jenisKegiatan)
    public KegiatanPencegahanPopup(List<MdlJenisKegiatanBasic> _jenisKegiatan)
    {
		InitializeComponent();

        TanggalAwal = DateTime.Today.AddDays(-1);
        TanggalAkhir = DateTime.Today;

        dtpTanggalAwal.Date = TanggalAwal;
        dtpTanggalAkhir.Date = TanggalAkhir;

        cmbJenisKegiatan.ItemsSource = _jenisKegiatan;
        cmbJenisKegiatan.DisplayMemberPath = "jenis_kegiatan";
        cmbJenisKegiatan.SelectedValuePath = "id";
        cmbJenisKegiatan.SelectedItem = _jenisKegiatan[0].id;
    }

    

    void OnYesButtonClicked(object? sender, EventArgs e)
    {
        TanggalAwal = dtpTanggalAwal.Date;
        TanggalAkhir = dtpTanggalAkhir.Date;
        if (cmbJenisKegiatan.SelectedItem != null)
        {
            IdJenisKegiatan = int.Parse(cmbJenisKegiatan.SelectedValue.ToString());
            Close(true);
        }
        
    }

    void OnNoButtonClicked(object? sender, EventArgs e) => Close(false);


}