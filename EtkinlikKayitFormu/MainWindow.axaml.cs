using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace EtkinlikKayitFormu;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void ChkBildirim_IsCheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (lblBildirimDurum == null)
            return;

        if (chkBildirim.IsChecked == true)
            lblBildirimDurum.Text = "Bildirim tercihi: Açık (E-posta ile bilgilendirilecek)";
        else
            lblBildirimDurum.Text = "Bildirim tercihi: Kapalı";
    }

    private void BtnKayit_Click(object? sender, RoutedEventArgs e)
    {
        // 1. Ad Soyad boş alan kontrolü
        if (string.IsNullOrWhiteSpace(txtAdSoyad.Text))
        {
            HataGoster("Ad Soyad alanı boş bırakılamaz.");
            return;
        }

        // 2. E-posta boş alan ve geçerlilik kontrolü
        if (string.IsNullOrWhiteSpace(txtEposta.Text))
        {
            HataGoster("E-posta alanı boş bırakılamaz.");
            return;
        }

        string eposta = txtEposta.Text.Trim();
        int atIndex = eposta.IndexOf('@');
        int dotIndex = eposta.LastIndexOf('.');
        if (atIndex <= 0 || dotIndex <= atIndex + 1 || dotIndex >= eposta.Length - 1)
        {
            HataGoster("Lütfen geçerli bir e-posta adresi giriniz (Örn: kullanici@ornek.com).");
            return;
        }

        // 3. Etkinlik türü ComboBox seçimi kontrolü
        if (cmbEtkinlikTuru.SelectedItem is not ComboBoxItem secilenEtkinlik || secilenEtkinlik.Content == null)
        {
            HataGoster("Lütfen katılmak istediğiniz etkinlik türünü seçiniz.");
            return;
        }

        // 4. Katılım şekli RadioButton seçimi kontrolü
        string katilimSekli = "Seçilmedi";
        if (rbYuzYuze.IsChecked == true) katilimSekli = "Yüz Yüze";
        else if (rbCevrimici.IsChecked == true) katilimSekli = "Çevrimiçi";

        if (katilimSekli == "Seçilmedi")
        {
            HataGoster("Lütfen katılım şeklini (Yüz Yüze veya Çevrimiçi) seçiniz.");
            return;
        }

        // 5. Bildirim CheckBox durumu
        string bildirim = chkBildirim.IsChecked == true ? "Evet (Açık)" : "Hayır (Kapalı)";

        // 6. Kayıt mesajını göster
        brdMesaj.Background = SolidColorBrush.Parse("#ECFDF5");
        brdMesaj.BorderBrush = SolidColorBrush.Parse("#A7F3D0");
        lblMesajBaslik.Foreground = SolidColorBrush.Parse("#065F46");
        lblMesajBaslik.Text = "KAYIT BAŞARILI";

        lblMesaj.Foreground = SolidColorBrush.Parse("#1E293B");
        lblMesaj.Text =
            $"Katılımcı: {txtAdSoyad.Text.Trim()}\n" +
            $"E-posta: {eposta}\n" +
            $"Etkinlik Türü: {secilenEtkinlik.Content}\n" +
            $"Katılım Şekli: {katilimSekli}\n" +
            $"Bildirim: {bildirim}";
    }

    private void BtnTemizle_Click(object? sender, RoutedEventArgs e)
    {
        txtAdSoyad.Text = string.Empty;
        txtEposta.Text = string.Empty;
        cmbEtkinlikTuru.SelectedIndex = -1;
        rbYuzYuze.IsChecked = false;
        rbCevrimici.IsChecked = false;
        chkBildirim.IsChecked = false;

        brdMesaj.Background = SolidColorBrush.Parse("#ECFDF5");
        brdMesaj.BorderBrush = SolidColorBrush.Parse("#A7F3D0");
        lblMesajBaslik.Foreground = SolidColorBrush.Parse("#065F46");
        lblMesajBaslik.Text = "KAYIT MESAJI";
        lblMesaj.Foreground = SolidColorBrush.Parse("#1E293B");
        lblMesaj.Text = "Form temizlendi. Yeni kayıt bilgilerini giriniz.";
    }

    private void HataGoster(string mesaj)
    {
        brdMesaj.Background = SolidColorBrush.Parse("#FEF2F2");
        brdMesaj.BorderBrush = SolidColorBrush.Parse("#FECACA");
        lblMesajBaslik.Foreground = SolidColorBrush.Parse("#991B1B");
        lblMesajBaslik.Text = "DOĞRULAMA HATASI";
        lblMesaj.Foreground = SolidColorBrush.Parse("#B91C1C");
        lblMesaj.Text = mesaj;
    }
}
