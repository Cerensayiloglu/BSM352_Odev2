
namespace BSM352_Odev2.Pages;

public partial class VKIHesaplama : ContentPage
{
    public VKIHesaplama()
    {
        InitializeComponent();

        VKIHesapla();
    }

    private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        KiloLabel.Text = $"{KiloSlider.Value:F0} kg";

        BoyLabel.Text = $"{BoySlider.Value:F0} cm";

        VKIHesapla();
    }

    private void VKIHesapla()
    {
        double kilo = KiloSlider.Value;

        
        double boy = BoySlider.Value / 100;

        
        double vki = kilo / (boy * boy);

        SonucLabel.Text = vki.ToString("F2");

        
        if (vki < 18.5)
        {
            DurumLabel.Text = "Zayıf";
        }
        else if (vki < 25)
        {
            DurumLabel.Text = "Normal";
        }
        else if (vki < 30)
        {
            DurumLabel.Text = "Fazla Kilolu";
        }
        else
        {
            DurumLabel.Text = "Obez";
        }
    }
}
