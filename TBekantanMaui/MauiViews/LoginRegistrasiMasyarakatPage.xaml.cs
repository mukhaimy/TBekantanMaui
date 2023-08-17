using TBekantanMaui.WApiModels;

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

    private async void DemoRegistrasi()
    {
        Services.Auth2Service auth2 = new Services.Auth2Service();
        // string s1 = await auth2.GetTest();
        // await DisplayAlert("HASIL TEST", s1, "OK");

        InputRegisterMasyarakatV2 inp = new InputRegisterMasyarakatV2()
        {
            alamat = "Jl. DEMO Besare XX no 55",
            email = "demo@gmail.zz",
            id_provinsi = "63",
            id_kota = "6371",
            id_district = "6371031",
            id_village = "6371031010",
            nama = "Roger Demo",
            no_identitas = "6309062901869902",
            no_telpon = "08971104888",
        };
        var hsl = await auth2.PostRegistrasi(inp);
        await DisplayAlert("REGISTRASI", "Status: " + hsl.data.ToString(), "OK");
        // var reg1 
    }

    private async void btnCancel_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..", true);
    }

    private async void btnSubmit_Clicked(object sender, EventArgs e)
    {
        bool isinputValid = await IsInputValid();
        if (!isinputValid)
        {
            return;
        }

        Services.Auth2Service auth2 = new Services.Auth2Service();
        
        InputRegisterMasyarakatV2 inp = new InputRegisterMasyarakatV2()
        {
            alamat = inputAlamat.Text,
            email = inputEmail.Text,
            id_provinsi = cmbProvinsi.SelectedValue.ToString(),
            id_kota = cmbKabupaten.SelectedValue.ToString(),
            id_district = cmbKecamatan.SelectedValue.ToString(),
            id_village = cmbKelurahan.SelectedValue.ToString(),
            nama = inputNama.Text,
            no_identitas = inputNik.Text,
            no_telpon = inputTelpon.Text,
        };
        var hsl = await auth2.PostRegistrasi(inp);
        
        if (hsl.status)
        {
            await DisplayAlert("Berhasil", "Silakan login dengan Nomor Telpon dan Password yang dikirim melalaui Whatsapp", "OK");
            await Shell.Current.GoToAsync("///prelogin", true);
        }
        else
        {
            await DisplayAlert("REGISTRASI", "Status: " + hsl.msg, "OK");
        }
    }

    #region Kelengkapan Submit Button

    #endregion
    private async Task<bool> IsEntryValid(Entry obj, string pesan)
    {
        if (string.IsNullOrEmpty(obj.Text))
        {
            await DisplayAlert("Input Error", pesan, "OK");
            return false;
        }
        return true;
    }

    private async Task<bool> IsSfComboValid(Syncfusion.Maui.Inputs.SfComboBox obj, string pesan)
    {
        if (obj.SelectedValue == null)
        {
            await DisplayAlert("Input Error", pesan, "OK");
            return false;
        }
        return true;
    }

    private async Task<bool> IsInputValid()
    {
        if (!(await IsEntryValid(inputNik, "NIK harus diisi"))) { return false; }
        
        if (inputNik.Text.Length < 14)
        {
            await DisplayAlert("Input Error", "NIK salah", "OK");
            return false;
        }

        if (!(await IsEntryValid(inputNama, "Nama harus diisi"))) { return false; }
        if (!(await IsEntryValid(inputTelpon, "Telpon harus diisi"))) { return false; }
        if (!(await IsEntryValid(inputTelpon2, "Telpon (ulang) harus diisi"))) { return false; }

        if(inputTelpon.Text != inputTelpon2.Text)
        {
            await DisplayAlert("Input Error", "Nomor telpon berbeda", "OK");
            return false;
        }

        if (!(await IsSfComboValid(cmbProvinsi, "Alamat Provinsi harus dipilih"))) { return false; }
        if (!(await IsSfComboValid(cmbKabupaten, "Alamat Kota / Kabupaten harus dipilih"))) { return false; }
        if (!(await IsSfComboValid(cmbKecamatan, "Alamat Kecamtan harus dipilih"))) { return false; }
        if (!(await IsSfComboValid(cmbKelurahan, "Alamat Kelurahan harus dipilih"))) { return false; }

        return true;

    }


}