using TBekantanMaui.MauiPopups;
using TBekantanMaui.MauiViews;

namespace TBekantanMaui;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("prelogin", typeof(PreLoginPage));
        Routing.RegisterRoute("main", typeof(MainPage));
        Routing.RegisterRoute("home", typeof(HomePage));
        // Routing.RegisterRoute("settings", typeof(SectionProfilePage));

        Routing.RegisterRoute(nameof(LoginMasyarakatPage), typeof(LoginMasyarakatPage));
        Routing.RegisterRoute(nameof(LoginPetugasPage), typeof(LoginPetugasPage));
        // Routing.RegisterRoute(nameof(PreLoginPage), typeof(PreLoginPage));

        // Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));

        Routing.RegisterRoute(nameof(SectionProfilePage), typeof(SectionProfilePage));
        Routing.RegisterRoute(nameof(SectionLaporanMasyarakatPage), typeof(SectionLaporanMasyarakatPage));
        Routing.RegisterRoute(nameof(SectionLaporanPetugasPage), typeof(SectionLaporanPetugasPage));

        Routing.RegisterRoute(nameof(ChildTelponPentingPage), typeof(ChildTelponPentingPage));
        Routing.RegisterRoute(nameof(ChildHaloPolisiPage), typeof(ChildHaloPolisiPage));
        Routing.RegisterRoute(nameof(ChildPesanUntukPetugasPage), typeof(ChildPesanUntukPetugasPage));
        Routing.RegisterRoute(nameof(ChildLaporKegiatanBekantanPage), typeof(ChildLaporKegiatanBekantanPage));
        Routing.RegisterRoute(nameof(ChildTest1Page), typeof(ChildTest1Page));

        Routing.RegisterRoute(nameof(ChildPenandaanRukanPage), typeof(ChildPenandaanRukanPage));
        Routing.RegisterRoute(nameof(ChildPenandaanBpkPage), typeof(ChildPenandaanBpkPage));
        // Routing.RegisterRoute(nameof(ChildPetaAreaPage), typeof(ChildPetaAreaPage));
        Routing.RegisterRoute(nameof(ChildPetaArea2Page), typeof(ChildPetaArea2Page));

        // Routing.RegisterRoute(nameof(FilterTitikPanasPopup), typeof(FilterTitikPanasPopup));
        // Routing.RegisterRoute(nameof(PrivacyPolicyPopup), typeof(PrivacyPolicyPopup));
        // Routing.RegisterRoute(nameof(KegiatanPencegahanPopup), typeof(KegiatanPencegahanPopup));

        Routing.RegisterRoute(nameof(ChildLaporTambangIlegalPage), typeof(ChildLaporTambangIlegalPage));
        Routing.RegisterRoute(nameof(ChildLaporKarhutlaPage), typeof(ChildLaporKarhutlaPage));
        Routing.RegisterRoute(nameof(ChildPrakiraanCuacaPage), typeof(ChildPrakiraanCuacaPage));
        Routing.RegisterRoute(nameof(ChildPesanUntukMasyarakatPage), typeof(ChildPesanUntukMasyarakatPage));

        Routing.RegisterRoute(nameof(LoginRegistrasiMasyarakatPage), typeof(LoginRegistrasiMasyarakatPage));

        Routing.RegisterRoute(nameof(ChildSebaranPanasPage), typeof(ChildSebaranPanasPage));

    }
}
