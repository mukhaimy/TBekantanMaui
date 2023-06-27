using CommunityToolkit.Maui.Views;


namespace TBekantanMaui.MauiPopups;

public partial class PopupFilterTitikPanasPage : Popup
{
    public DateTime TanggalAwal { get; set; }
    public DateTime TanggalAkhir { get; set; }
    public string Provinsi { get; set; } = string.Empty;

    public PopupFilterTitikPanasPage()
	{
		InitializeComponent();
        TanggalAwal = DateTime.Today.AddDays(-1);
        TanggalAkhir = DateTime.Today;

        dtpTanggalAwal.Date = TanggalAwal;
        dtpTanggalAkhir.Date = TanggalAkhir;
        cmbProvinsi.ItemsSource = NamaProvinsi();

        
    }

    private List<string> NamaProvinsi()
    {
        List<string> provinsi = new List<string>()
        {
            "Aceh",
            "Sumatera Utara",
            "Sumatera Barat",
            "Riau",
            "Kepulauan Riau",
            "Jambi",
            "Bengkulu",
            "Sumatera Selatan",
            "Bangka Belitung",
            "Lampung",
            "Banten",
            "DKI Jakarta",
            "Jawa Barat",
            "Jawa Tengah",
            "DI Yogyakarta",
            "Jawa Timur",
            "Bali",
            "Nusa Tenggara Barat",
            "Nusa Tenggara Timur",
            "Kalimantan Barat",
            "Kalimantan Tengah",
            "Kalimantan Selatan",
            "Kalimantan Timur",
            "Kalimantan Utara",
            "Gorontalo",
            "Sulawesi Utara",            
            "Sulawesi Tengah",
            "Sulawesi Barat",
            "Sulawesi Selatan",
            "Sulawesi Tenggara",
            "Maluku",
            "Maluku Utara",            
            "Papua",
            "Papua Barat",
            "Papua Selatan", 
            "Papua Tengah", 
            "Papua Pegunungan", 
            "Papua Barat Daya"
        };
        return provinsi.OrderBy(x => x).ToList();
    }

    void OnYesButtonClicked(object? sender, EventArgs e)
    {
        TanggalAwal = dtpTanggalAwal.Date;
        TanggalAkhir = dtpTanggalAkhir.Date;
        if (cmbProvinsi.SelectedValue != null)
        {
            Provinsi = cmbProvinsi.SelectedValue.ToString();
        }
        else
        {
            Provinsi = string.Empty;
        }
        

        Close(true);
    }

    void OnNoButtonClicked(object? sender, EventArgs e) => Close(false);

}

