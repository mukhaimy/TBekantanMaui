using TBekantanMaui.WApiModels;

namespace TBekantanMaui.MauiViews;

public partial class LoginMasyarakatPage : ContentPage
{
	public LoginMasyarakatPage()
	{
		InitializeComponent();
	}

   private async void LoginButton_Clicked(object sender, EventArgs e)
   {
      btnLogin.IsEnabled = false;
      btnLupaPassword.IsEnabled = false;
      // await SecureStorage.SetAsync("hasAuth", "true");
      // Preferences.Set("hasAuth", true);
      ObjLoginMasyarakat loginMasyarakat1 = await DoLogin(entryUsername.Text, entryPassword.Text);
      if (loginMasyarakat1 == null)
      {
         await DisplayAlert("Login Error", "Username atau Password SALAH", "OK");

         btnLogin.IsEnabled = true;
         btnLupaPassword.IsEnabled = true;
         return;
      }

      if (loginMasyarakat1.is_login)
      {
         Preferences.Set("hasAuth", true);
         Preferences.Set("username", entryUsername.Text);

         if (loginMasyarakat1.data != null)
         {
            Preferences.Set("nama_person", loginMasyarakat1.data.nama);
            Preferences.Set("id_user", loginMasyarakat1.data.id);
         }
         else
         {
            Preferences.Set("nama_person", "?");
         }
         Preferences.Set("is_petugas", false);
         Preferences.Set("is_masyarakat", true);

         btnLogin.IsEnabled = true;
         btnLupaPassword.IsEnabled = true;

         await Shell.Current.GoToAsync($"///home");

      }
      else
      {
         await DisplayAlert("Login Error", "Username atau Password SALAH", "OK");

         btnLogin.IsEnabled = true;
         btnLupaPassword.IsEnabled = true;
      }

   }

   private async void btnLupaPassword_Clicked(object sender, EventArgs e)
   {
        string notelp = await DisplayPromptAsync("TELPON", 
            "Masukkan Nomor Telpon Anda ('Password akan dikirim melalui pesan Whatsapp')", 
            initialValue: "08", maxLength: 15, keyboard: Keyboard.Telephone);
        if(notelp.Length > 8)
        {
            Services.Auth2Service auth2 = new Services.Auth2Service();
            ObjBaseOutput s1 = await auth2.ResetPasswordMasyarakat(notelp);
            await DisplayAlert("Reset Password", s1.msg, "OK");
        }
        else
        {
            await DisplayAlert("Reset Password", "Silakan masukkan nomor telpon yang benar", "OK");
        }
    }

    private async Task<ObjLoginMasyarakat> DoLogin(string username, string password)
   {
      var mainData = await Services.BasicBekantanApiQuery.PostLoginMasyarakat(username, password);
      return mainData;
   }

    private async void btnRegister_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(LoginRegistrasiMasyarakatPage));
    }
}