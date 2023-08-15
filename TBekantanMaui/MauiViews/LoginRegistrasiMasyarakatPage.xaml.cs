namespace TBekantanMaui.MauiViews;

public partial class LoginRegistrasiMasyarakatPage : ContentPage
{
	public LoginRegistrasiMasyarakatPage()
	{
		InitializeComponent();

        this.Loaded += LoginRegistrasiMasyarakatPage_Loaded;

        cmbProvinsi.SelectionChanged += CmbProvinsi_SelectionChanged;
        cmbKabupaten.SelectionChanged += CmbKabupaten_SelectionChanged;
        cmbKecamatan.SelectionChanged += CmbKecamatan_SelectionChanged;

    }

    private async void LoginRegistrasiMasyarakatPage_Loaded(object sender, EventArgs e)
    {
        string province_id = "63";

        Services.DaerahBekantanApiQuery daerah = new Services.DaerahBekantanApiQuery();
        var provinsiSet = await daerah.GetProvinsi();
        var provinsi_kalsel = provinsiSet.FirstOrDefault(x => x.id == province_id);        
        cmbProvinsi.ItemsSource = provinsiSet;
        cmbProvinsi.DisplayMemberPath = "name";
        cmbProvinsi.SelectedValuePath = "id";
        cmbProvinsi.SelectedItem = provinsi_kalsel;

        cmbKabupaten.ItemsSource = await daerah.GetKabupaten(province_id);
        cmbKabupaten.DisplayMemberPath = "name";
        cmbKabupaten.SelectedValuePath = "id";
    }

    private async void CmbKecamatan_SelectionChanged(object sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
    {
        if (cmbKecamatan.SelectedValue == null)
        {
            return;
        }
        Services.DaerahBekantanApiQuery daerah = new Services.DaerahBekantanApiQuery();
        cmbKelurahan.ItemsSource = await daerah.GetKelurahan(cmbKecamatan.SelectedValue.ToString());
        cmbKelurahan.DisplayMemberPath = "name";
        cmbKelurahan.SelectedValuePath = "id";
    }

    private async void CmbKabupaten_SelectionChanged(object sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
    {
        if (cmbKabupaten.SelectedValue == null)
        {
            return;
        }
        Services.DaerahBekantanApiQuery daerah = new Services.DaerahBekantanApiQuery();
        cmbKecamatan.ItemsSource = await daerah.GetKecamatan(cmbKabupaten.SelectedValue.ToString());
        cmbKecamatan.DisplayMemberPath = "name";
        cmbKecamatan.SelectedValuePath = "id";
    }

    private async void CmbProvinsi_SelectionChanged(object sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
    {
        if (cmbProvinsi.SelectedValue == null)
        {
            return;
        }
        Services.DaerahBekantanApiQuery daerah = new Services.DaerahBekantanApiQuery();
        cmbKabupaten.ItemsSource = await daerah.GetKabupaten(cmbProvinsi.SelectedValue.ToString());
        cmbKabupaten.DisplayMemberPath = "name";
        cmbKabupaten.SelectedValuePath = "id";
    }

    private void btnSubmit_Clicked(object sender, EventArgs e)
    {

    }

    private void btnCancel_Clicked(object sender, EventArgs e)
    {

    }
}