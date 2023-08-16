using System;
using TBekantanMaui.WApiModels;

namespace TBekantanMaui.MauiViews;

public partial class LoginPetugasPage : ContentPage
{
   public LoginPetugasPage()
   {
      InitializeComponent();
   }

   private async void LoginButton_Clicked(object sender, EventArgs e)
   {
      btnLogin.IsEnabled = false;
      btnLupaPassword.IsEnabled = false;
      // await SecureStorage.SetAsync("hasAuth", "true");
      // Preferences.Set("hasAuth", true);
      ObjLoginPetugas loginPetugas1 = await DoLogin(entryUsername.Text, entryPassword.Text);
      if (loginPetugas1 == null)
      {
         await DisplayAlert("Login Error", "Username atau Password SALAH", "OK");

         btnLogin.IsEnabled = true;
         btnLupaPassword.IsEnabled = true;
         return;
      }

      if (loginPetugas1.is_login)
      {
         Preferences.Set("hasAuth", true);
         Preferences.Set("username", entryUsername.Text);

         if (loginPetugas1.data != null)
         {
            Preferences.Set("nama_person", loginPetugas1.data.nama);
            Preferences.Set("id_user", loginPetugas1.data.id);            
         }
         else
         {
            Preferences.Set("nama_person", "?");
         }
         Preferences.Set("is_petugas", true);
         Preferences.Set("is_masyarakat", false);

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
        await DisplayAlert("Reset Password", "Silakan hubungi DITRESKRIMSUS POLDA KALSEL untuk proses reset password", "OK");
   }

   private async Task<ObjLoginPetugas> DoLogin(string username, string password)
   {
      var mainData = await Services.BasicBekantanApiQuery.PostLoginPetugas(username, password);
      return mainData;
   }
}