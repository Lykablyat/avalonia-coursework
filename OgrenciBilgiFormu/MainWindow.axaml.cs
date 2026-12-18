using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace OgrenciBilgiFormu;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void BtnGoster_Click(object? sender, RoutedEventArgs e)
    {
        // 1. Ad ve Soyad boş alan kontrolü
        if (string.IsNullOrWhiteSpace(txtAd.Text) ||
            string.IsNullOrWhiteSpace(txtSoyad.Text))
        {
            HataGoster("Ad ve soyad boş bırakılamaz.");
            return;
        }

        // 2. Öğrenci numarası boş alan ve sayısal dönüşüm (TryParse) kontrolü
        if (string.IsNullOrWhiteSpace(txtOgrenciNo.Text))
        {
            HataGoster("Öğrenci numarası alanı boş bırakılamaz.");
            return;
        }

        if (!int.TryParse(txtOgrenciNo.Text.Trim(), out int ogrenciNo) || ogrenciNo <= 0)
        {
            HataGoster("Lütfen geçerli bir sayısal öğrenci numarası giriniz.");
            return;
        }

        // 3. Bölüm seçimi kontrolü
        if (cmbBolum.SelectedItem is not ComboBoxItem secilenBolum || secilenBolum.Content == null)
        {
            HataGoster("Lütfen öğrencinin bölümünü seçiniz.");
            return;
        }

        // 4. Sınıf RadioButton seçimi okuma
        string sinif = "Seçilmedi";
        if (rb1.IsChecked == true) sinif = "1";
        else if (rb2.IsChecked == true) sinif = "2";
        else if (rb3.IsChecked == true) sinif = "3";
        else if (rb4.IsChecked == true) sinif = "4";

        if (sinif == "Seçilmedi")
        {
            HataGoster("Lütfen sınıf düzeyini (1-4) seçiniz.");
            return;
        }

        // 5. Aktiflik CheckBox okuma
        string durum = chkAktif.IsChecked == true ? "Aktif" : "Pasif";

        // 6. Sonucu ekranda göster
        brdSonuc.Background = SolidColorBrush.Parse("#ECFDF5");
        brdSonuc.BorderBrush = SolidColorBrush.Parse("#A7F3D0");
        lblSonucBaslik.Foreground = SolidColorBrush.Parse("#065F46");
        lblSonucBaslik.Text = "SONUÇ";

        lblSonuc.Foreground = SolidColorBrush.Parse("#1E293B");
        lblSonuc.Text =
            $"Öğrenci: {txtAd.Text.Trim()} {txtSoyad.Text.Trim()}\n" +
            $"Numara: {ogrenciNo}\n" +
            $"Bölüm: {secilenBolum.Content}\n" +
            $"Sınıf: {sinif}\n" +
            $"Durum: {durum}";
    }

    private void BtnTemizle_Click(object? sender, RoutedEventArgs e)
    {
        txtAd.Text = string.Empty;
        txtSoyad.Text = string.Empty;
        txtOgrenciNo.Text = string.Empty;
        cmbBolum.SelectedIndex = -1;
        rb1.IsChecked = false;
        rb2.IsChecked = false;
        rb3.IsChecked = false;
        rb4.IsChecked = false;
        chkAktif.IsChecked = false;

        brdSonuc.Background = SolidColorBrush.Parse("#ECFDF5");
        brdSonuc.BorderBrush = SolidColorBrush.Parse("#A7F3D0");
        lblSonucBaslik.Foreground = SolidColorBrush.Parse("#065F46");
        lblSonucBaslik.Text = "SONUÇ";
        lblSonuc.Foreground = SolidColorBrush.Parse("#1E293B");
        lblSonuc.Text = "Form temizlendi. Yeni öğrenci bilgilerini giriniz.";
    }

    private void HataGoster(string mesaj)
    {
        brdSonuc.Background = SolidColorBrush.Parse("#FEF2F2");
        brdSonuc.BorderBrush = SolidColorBrush.Parse("#FECACA");
        lblSonucBaslik.Foreground = SolidColorBrush.Parse("#991B1B");
        lblSonucBaslik.Text = "DOĞRULAMA HATASI";
        lblSonuc.Foreground = SolidColorBrush.Parse("#B91C1C");
        lblSonuc.Text = mesaj;
    }
}

