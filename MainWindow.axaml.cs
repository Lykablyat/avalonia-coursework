using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace adsoyad;

public partial class MainWindow : Window
{
    private int _aktifSayfa = 1;

    public MainWindow()
    {
        InitializeComponent();
        SayfaGoster(1);
    }

    private void BtnNavBolum_Click(object? sender, RoutedEventArgs e)
    {
        SayfaGoster(1);
    }

    private void BtnNavOgrenci_Click(object? sender, RoutedEventArgs e)
    {
        SayfaGoster(2);
    }

    private void BtnNavEtkinlik_Click(object? sender, RoutedEventArgs e)
    {
        SayfaGoster(3);
    }

    private void SayfaGoster(int sayfaNo)
    {
        _aktifSayfa = sayfaNo;

        viewBolumSecimi.IsVisible = (sayfaNo == 1);
        viewOgrenciBilgi.IsVisible = (sayfaNo == 2);
        viewEtkinlikKayit.IsVisible = (sayfaNo == 3);

        ButonStiliGuncelle(btnNavBolum, sayfaNo == 1);
        ButonStiliGuncelle(btnNavOgrenci, sayfaNo == 2);
        ButonStiliGuncelle(btnNavEtkinlik, sayfaNo == 3);

        if (sayfaNo == 1)
        {
            lblAktifProje.Text = "Aktif Bağımsız Proje: BolumSecimiUygulamasi/BolumSecimiUygulamasi.csproj (Mini Uygulama: Bölüm Seçimi)";
        }
        else if (sayfaNo == 2)
        {
            lblAktifProje.Text = "Aktif Bağımsız Proje: OgrenciBilgiFormu/OgrenciBilgiFormu.csproj (Ana Uygulama: Öğrenci Bilgi Formu)";
        }
        else if (sayfaNo == 3)
        {
            lblAktifProje.Text = "Aktif Bağımsız Proje: EtkinlikKayitFormu/EtkinlikKayitFormu.csproj (Sınıf İçi Uygulama: Etkinlik Kayıt Formu)";
        }
    }

    private static void ButonStiliGuncelle(Button btn, bool aktif)
    {
        if (aktif)
        {
            btn.Background = SolidColorBrush.Parse("#0D9488");
            btn.Foreground = SolidColorBrush.Parse("#FFFFFF");
            btn.BorderBrush = SolidColorBrush.Parse("#14B8A6");
            btn.BorderThickness = new Avalonia.Thickness(1);
        }
        else
        {
            btn.Background = SolidColorBrush.Parse("#1E293B");
            btn.Foreground = SolidColorBrush.Parse("#CBD5E1");
            btn.BorderBrush = SolidColorBrush.Parse("#334155");
            btn.BorderThickness = new Avalonia.Thickness(1);
        }
    }

    private void BtnBagimsizAc_Click(object? sender, RoutedEventArgs e)
    {
        if (_aktifSayfa == 1)
        {
            var pencere = new BolumSecimiUygulamasi.MainWindow();
            pencere.Show();
        }
        else if (_aktifSayfa == 2)
        {
            var pencere = new OgrenciBilgiFormu.MainWindow();
            pencere.Show();
        }
        else if (_aktifSayfa == 3)
        {
            var pencere = new EtkinlikKayitFormu.MainWindow();
            pencere.Show();
        }
    }
}
