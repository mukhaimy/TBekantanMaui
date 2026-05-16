using System.Text;
using TBekantanMaui.WApiModels;

namespace TBekantanMaui.MauiViews;

public partial class ChildPrakiraanCuacaPage : ContentPage
{
    private List<DatumBmkgCuaca> listCuaca = new List<DatumBmkgCuaca>();

    public ChildPrakiraanCuacaPage()
	{
		InitializeComponent();

    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        listCuaca = await Services.CuacaBmkgApiQuery.GetCuacaBmkg();

        var htmlSource = new HtmlWebViewSource();
        htmlSource.Html = await TulisHtml(listCuaca);
        webView1.Source = htmlSource;
    }

    public async Task<string> TulisHtml(List<DatumBmkgCuaca> listCuaca)
    {
        #region Definisi awal dan akhir
        var sbHead = new System.Text.StringBuilder(800);
        sbHead.AppendLine(@"<!DOCTYPE html>");
        sbHead.AppendLine(@"<html lang=""id"">");
        sbHead.AppendLine(@"<head>");
        sbHead.AppendLine(@"  <meta charset=""UTF-8"">");
        sbHead.AppendLine(@"  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">");
        sbHead.AppendLine(@"  <title>Data Cuaca</title>");
        sbHead.AppendLine(@"  <style>");
        sbHead.AppendLine(@"    body{font-family: Helvetica, sans-serif;margin:20px;font-size:12px;}");
        sbHead.AppendLine(@"    .forecast-title{font-size:16px;padding-left:2px;margin-top:16px;}");
        sbHead.AppendLine(@"    table{border-collapse:collapse;}");
        sbHead.AppendLine(@"	td{border: 1px solid #000;border-collapse: collapse;padding: 2px 4px;}");
        sbHead.AppendLine(@"    tr.atas{border:1px solid #000;border-collapse: collapse;background:#c7d5ef;text-align:center;}");
        sbHead.AppendLine(@"    td.judul{font-size:16px;padding-top:24px;}");
        sbHead.AppendLine(@"    td.number{text-align:right;}");
        sbHead.AppendLine(@"    .center{text-align:center;}");
        sbHead.AppendLine(@"	.no-border td{border:none;}");
        sbHead.AppendLine(@"  </style>");
        sbHead.AppendLine(@"</head><body><div style:'padding-right:20px'><table>");

        string endPart = "</table></div></body></html>";

        var sbTableHead = new System.Text.StringBuilder(400);
        sbTableHead.AppendLine(@"<tr class=""no-border"">");
        sbTableHead.AppendLine(@"<td></td>");
        sbTableHead.AppendLine(@"<td class=""judul"" colspan=""5"" >_waktu_</td>");
        sbTableHead.AppendLine(@"</tr>");
        sbTableHead.AppendLine(@"<tr class=""atas"">");

        sbTableHead.AppendLine(@"<td>Kode</td>");
        sbTableHead.AppendLine(@"<td>Kab/Kota</td>");
        sbTableHead.AppendLine(@"<td>Deskripsi</td>");
        sbTableHead.AppendLine(@"<td>Suhu (C)</td>");
        sbTableHead.AppendLine(@"<td>Lembap (&percnt;)</td>");
        sbTableHead.AppendLine(@"<td>Arah Angin</td>");
        sbTableHead.AppendLine(@"<td>Jarak Pandang</td>");
        sbTableHead.AppendLine(@"<td>Kode Cuaca</td>");
        sbTableHead.AppendLine(@"</tr>");
        string sbTableHeadStr = sbTableHead.ToString();

        StringBuilder sbPerRow = new System.Text.StringBuilder(500);
        sbPerRow.AppendLine(@"<tr>");
        sbPerRow.AppendLine(@"<td class=""center"">_kode_kabkota_</td>");
        sbPerRow.AppendLine(@"<td>_kabkota_</td>");
        sbPerRow.AppendLine(@"<td>_deskripsi_</td>");
        sbPerRow.AppendLine(@"<td class=""number"">_suhu_</td>");
        sbPerRow.AppendLine(@"<td class=""number"">_lembap_</td>");
        sbPerRow.AppendLine(@"<td class=""number"">_arah_angin_</td>");
        sbPerRow.AppendLine(@"<td class=""number"">_jarak_pandang_</td>");
        sbPerRow.AppendLine(@"<td class=""number"">_kode_cuaca_</td>");
        sbPerRow.AppendLine(@"</tr>");
        string sbPerRowStr = sbPerRow.ToString();

        #endregion

        var distinctWaktu = listCuaca.Select(d => d.realWaktu).Distinct().ToList();

        string isiTable = "";
        foreach (var itemWaktu in distinctWaktu)
        {
            isiTable += sbTableHeadStr.Replace("_waktu_", itemWaktu.ToString("dd MMMM yyyy HH:mm")) + Environment.NewLine;

            var listPerWaktu = listCuaca.Where(d => d.realWaktu == itemWaktu).OrderBy(x => x.kode_kabkota).ToList();
            // sbPerRowStr = sbPerRowStr.Replace("_kode_kabkota_", item.);
            foreach (var itemCuaca in listPerWaktu)
            {
                isiTable += sbPerRowStr
                    .Replace("_kode_kabkota_", itemCuaca.kode_kabkota)
                    .Replace("_kabkota_", itemCuaca.kabupaten_kota)
                    .Replace("_deskripsi_", itemCuaca.deskripsi)
                    .Replace("_suhu_", itemCuaca.suhu)
                    .Replace("_lembap_", itemCuaca.kelembapan_persen)
                    .Replace("_arah_angin_", itemCuaca.angin)
                    .Replace("_jarak_pandang_", itemCuaca.jarak_pandang)
                    .Replace("_kode_cuaca_", itemCuaca.kode_cuaca);
                isiTable += Environment.NewLine;
            }

        }



        string hsl = sbHead.ToString() + isiTable + endPart;
        return hsl;
        
    }

    
}