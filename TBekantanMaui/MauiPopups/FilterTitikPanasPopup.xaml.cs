using CommunityToolkit.Maui.Core.Views;
using CommunityToolkit.Maui.Views;


namespace TBekantanMaui.MauiPopups;



public partial class FilterTitikPanasPopup : Popup
{
    public DateTime TanggalAwal { get; set; }
    public DateTime TanggalAkhir { get; set; }
    public string Provinsi { get; set; } = string.Empty;
    public bool IsHigh { get; set; } = true;
    public bool IsMedium { get; set; } = true;
    public bool IsLow { get; set; } = true;

    public FilterTitikPanasPopup()
	{
		InitializeComponent();
        TanggalAwal = DateTime.Today.AddDays(-1);
        TanggalAkhir = DateTime.Today;

        dtpTanggalAwal.Date = TanggalAwal;
        dtpTanggalAkhir.Date = TanggalAkhir;
        cmbProvinsi.ItemsSource = NamaProvinsi();
        cmbProvinsi.SelectedItem = "Kalimantan Selatan";

        swHigh.IsChecked = true;
        swMedium.IsChecked = true;
        swLow.IsChecked = true;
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
        try
        {
            if (IsHigh == false && IsMedium == false && IsLow == false)
            {
                lblTingkatKepercayaan.IsVisible = true;
                return;
            }
            IsHigh = swHigh.IsChecked;
            IsMedium = swMedium.IsChecked;
            IsLow = swLow.IsChecked;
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
        catch (Exception ex)
        {
            
            Console.WriteLine(">>: ERR: " + ex.Message);
            if (ex.InnerException != null)
            {
                Console.WriteLine(ex.InnerException?.Message);
            }            
        }
        
    }

    void OnNoButtonClicked(object? sender, EventArgs e) => Close(false);

}

