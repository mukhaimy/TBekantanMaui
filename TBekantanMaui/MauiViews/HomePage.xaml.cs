namespace TBekantanMaui.MauiViews;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }


    protected override void OnAppearing()
    {
        base.OnAppearing();

        //MyPermissions permissions = new MyPermissions();
        //await permissions.RequestPermission();

        #region Menu Grid
        gridPetugas.IsVisible = false;
        gridMasyarakat.IsVisible = false;
        bool isPetugas = Preferences.Get("is_petugas", false);
        if (isPetugas)
        {
            gridPetugas.IsVisible = true;
            gridMasyarakat.IsVisible = false;
        }
        else
        {
            bool isMasyarakat = Preferences.Get("is_masyarakat", false);
            if (isMasyarakat)
            {
                gridPetugas.IsVisible = false;
                gridMasyarakat.IsVisible = true;
            }
        }
        #endregion
    }

    private async Task<bool> CekAksesLokasi()
    {
        bool isLocationGranted = await MyPermissions.IsLocationGranted();
        if (!isLocationGranted)
        {
            await DisplayAlert("Location", "Maaf bagian ini tidak bisa digunakan.\n Karena Akses LOKASI untuk Aplikasi tidak diizinkan", "OK");
            return false;
        }
        return true;
    }
    // onPetaAreaClicked
    private async void OnPetaAreaClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ChildPetaArea2Page));
    }

    // OnLaporKegiatanClicked
    private async void OnLaporKegiatanClicked(object sender, EventArgs e)
    {
        if (await CekAksesLokasi())
        {
            await Shell.Current.GoToAsync(nameof(ChildLaporKegiatanBekantanPage));
        }
    }

    // OnPesanUntukPetugasClicked
    private async void OnPesanUntukPetugasClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ChildPesanUntukPetugasPage));
    }

    // OnTelponPentingClicked
    private async void OnTelponPentingClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ChildTelponPentingPage));
    }

    // OnHaloPolisiClicked
    private async void OnHaloPolisiClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ChildHaloPolisiPage));
    }

    // OnPenandaanBpkClicked
    private async void OnPenandaanBpkClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ChildPenandaanBpkPage));
    }

    // OnPenandaanRukanBhabinClicked
    private async void OnPenandaanRukanBhabinClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ChildPenandaanRukanPage));
    }

    // OnAplikasiTimestampClicked
    private async void OnAplikasiTimestampClicked(object sender, EventArgs e)
    {
        // await DisplayAlert("Alert", "Belum Selesai", "OK");
        await Shell.Current.GoToAsync(nameof(ChildTest1Page));
    }

    #region Masyarakat
    //onLaporKarthutlaClicked
    private async void OnLaporKarhutlaClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ChildLaporKarhutlaPage));
    }

    // OnPesanUntukMasyarakatClicked
    private async void OnPesanUntukMasyarakatClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ChildPesanUntukMasyarakatPage));
    }

    // OnLaporanTambangIlegalClicked
    private async void OnLaporanTambangIlegalClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ChildLaporTambangIlegalPage));
    }
    #endregion


    // OnPrakiraanCuacaClicked
    private async void OnPrakiraanCuacaClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ChildPrakiraanCuacaPage));
    }

    // OnSebaranPanasClicked
    private async void OnSebaranPanasClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ChildSebaranPanasPage));
    }
}