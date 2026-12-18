using Avalonia.Controls;
using Avalonia.Interactivity;

namespace BolumSecimiUygulamasi;

public partial class BolumSecimiView : UserControl
{
    public BolumSecimiView()
    {
        InitializeComponent();
    }

    private void CmbBolum_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (lblSonuc == null || lblIndeksBilgi == null)
            return;

        if (cmbBolum.SelectedItem is ComboBoxItem secilenOge && secilenOge.Content != null)
        {
            lblSonuc.Text = $"Seçilen bölüm: {secilenOge.Content}";
            lblIndeksBilgi.Text = $"SelectedIndex: {cmbBolum.SelectedIndex}";
        }
        else
        {
            lblSonuc.Text = "Seçilen bölüm: Henüz seçim yapılmadı";
            lblIndeksBilgi.Text = "SelectedIndex: -1 (Seçim yok)";
        }
    }

    private void BtnTemizle_Click(object? sender, RoutedEventArgs e)
    {
        cmbBolum.SelectedIndex = -1;
    }
}

