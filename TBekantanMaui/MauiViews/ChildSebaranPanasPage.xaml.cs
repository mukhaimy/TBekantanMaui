using CommunityToolkit.Maui.Core.Extensions;
using System.Linq;
using TBekantanMaui.WApiModels.Peta;

namespace TBekantanMaui.MauiViews;

public partial class ChildSebaranPanasPage : ContentPage
{
    public DateTime TanggalAwal { get; set; }
    public DateTime TanggalAkhir { get; set; }
    public string Provinsi { get; set; } = string.Empty;

    public ChildSebaranPanasPage()
	{
		InitializeComponent();
        TanggalAwal = DateTime.Today.AddDays(-1);
        TanggalAkhir = DateTime.Today;
        Provinsi = "Kalimantan Selatan";

        dtpTanggalAwal.Date = TanggalAwal;
        dtpTanggalAkhir.Date = TanggalAkhir;
        cmbProvinsi.ItemsSource = NamaProvinsi();
        cmbProvinsi.SelectedItem = Provinsi;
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


    private async void btnRun_Clicked(object sender, EventArgs e)
    {
        btnRun.IsEnabled = false;
        if (cmbProvinsi.SelectedValue == null)
        {
            await DisplayAlert("Provinsi", "Silakan pilih Provinsi", "OK");
            btnRun.IsEnabled = true;
            return;
        }
        Services.DaerahBekantanApiQuery daerah
            = new Services.DaerahBekantanApiQuery();

        // ambil data provinsi id
        #region Get Data Province
        //Provinsi = cmbProvinsi.SelectedValue.ToString();

        //var provinces = await daerah.GetProvinsi();
        //if(provinces == null)
        //{
        //    btnRun.IsEnabled = true;
        //    return;
        //}
        //var province1 = provinces.FirstOrDefault(x => x.name.ToLower() == Provinsi.ToLower());
        //if (province1 == null)
        //{
        //    btnRun.IsEnabled = true;
        //    return;
        //}
        //string province_id = province1.id;
        #endregion

        // dapatkan semua kota pada provinsiId
        // var kabupatenSet = await daerah.GetKabupaten(province_id);


        // dapatkan panas pada provinsi
        var panasInProvinsiSet = await PanasInProvinsi();

        // get kabupaten
        var kabupatenSet = panasInProvinsiSet.GroupBy(x => x.kabupaten)
            .Select(grp => grp.Key).ToList();
        // Buat List SebaranPanas
        List<Models.SebaranPanas> sebaranSet = new List<Models.SebaranPanas>();
        foreach (var item in kabupatenSet)
        {
            //string sname = item.Replace("KABUPATEN", "");
            //sname = sname.Replace("KOTA", "");
            //sname = sname.Trim();
            sebaranSet.Add(new Models.SebaranPanas() { Kabupaten = item.Trim() });
        }


        // buat sebaran panas
        foreach (var item in panasInProvinsiSet)
        {
            var sebaran1 = sebaranSet.FirstOrDefault(
            x => x.Kabupaten.ToLower() == item.kabupaten.ToLower());
            if (sebaran1 == null)
            {
                Console.WriteLine("Kabupaten tidak tercatat");
            }
            else
            {
                if (item.tingkat_percaya >= 9)  // high
                {
                    ++sebaran1.NHigh;
                }
                else if(item.tingkat_percaya == 8)  // medium
                {
                    ++sebaran1.NMedium;
                }
                else
                {
                    ++sebaran1.NLow;
                }
            }
            
        }


        // tambahkan ke grid
        dataGrid.ItemsSource = sebaranSet.ToObservableCollection();
        btnRun.IsEnabled = true;
    }

    private async Task<MdlPetaPanas[]> PanasInProvinsi()
    {
        string provinsi = cmbProvinsi.SelectedValue.ToString();
        DateTime d0 = dtpTanggalAwal.Date;
        DateTime d1 = dtpTanggalAkhir.Date;
        bool isTHigh = true;
        bool isTMedium = true;
        bool isTLow = true;
        if (d0 > d1)
        {
            (d0, d1) = (d1, d0);
        }
        Services.Maps.TitikPanasService service =
                    new Services.Maps.TitikPanasService(provinsi, d0, d1, 
                    isTHigh, isTMedium, isTLow);

        ObjPetaPanas xfire = await service.PostPetaApi();
        return xfire.data;
    }
}