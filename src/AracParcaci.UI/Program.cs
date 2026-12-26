using System.Globalization;
using AracParcaci.AI;
using AracParcaci.Data;
using AracParcaci.Interfaces;
using AracParcaci.Services;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AracParcaci.UI;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        var kultur = new CultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = kultur;
        CultureInfo.DefaultThreadCurrentUICulture = kultur;
        Thread.CurrentThread.CurrentCulture = kultur;
        Thread.CurrentThread.CurrentUICulture = kultur;

        ApplicationConfiguration.Initialize();
        TemaUygula();

        try
        {
            var yapilandirma = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false)
                .AddEnvironmentVariables()
                .Build();

            var hizmetler = new ServiceCollection();
            hizmetler.AddSingleton<IConfiguration>(yapilandirma);
            hizmetler.AddVeriKatmani(BaglantiAyarlari.BaglantiDizesiOku(yapilandirma));
            hizmetler.AddSingleton<IFiyatHesaplayici, FiyatHesaplayici>();
            hizmetler.AddSingleton<IParcaServisi, ParcaServisi>();
            hizmetler.AddSingleton<IStokServisi, StokServisi>();
            hizmetler.AddSingleton<ICariServisi, CariServisi>();
            hizmetler.AddSingleton<IDashboardServisi, DashboardServisi>();
            hizmetler.AddSingleton<IYapayZekaAsistani, YapayZekaAsistani>();

            using var saglayici = hizmetler.BuildServiceProvider();
            VeritabaniniHazirla(saglayici);
            if (args.Any(a => a.Equals("--seed-only", StringComparison.OrdinalIgnoreCase)))
                return;

            Application.Run(new MainForm(saglayici));
        }
        catch (Exception ex)
        {
            var mesaj = ex.InnerException == null
                ? ex.Message
                : ex.Message + Environment.NewLine + Environment.NewLine + ex.InnerException.Message;
            XtraMessageBox.Show(mesaj, "OtoDestek", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void VeritabaniniHazirla(IServiceProvider saglayici)
    {
        try
        {
            var fabrika = saglayici.GetRequiredService<IDbContextFactory<AppDbContext>>();
            using var db = fabrika.CreateDbContext();
            db.Database.EnsureCreated();
            VeriTohumlayici.Tohumla(db);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "SQL Server LocalDB hazırlanamadı. LocalDB kurulu olmalı ve bağlantı dizesi appsettings.Local.json veya ARACPARCACI_CONNECTION ile verilmelidir.",
                ex);
        }
    }

    private static void TemaUygula()
    {
        try
        {
            WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.25F);
            UserLookAndFeel.Default.SetSkinStyle("WXI");
        }
        catch
        {
            // Tema yüklenemezse DevExpress varsayılan görünümü kullanılır.
        }
    }
}
