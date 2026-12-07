
using System.Globalization;
namespace BSM352_Odev2.Pages;



public partial class KrediHesaplama : ContentPage
{
	public KrediHesaplama()
	{
		InitializeComponent();
	}
	private void VadeSlider_ValueChanged(object sender, ValueChangedEventArgs e)
	{
		int vade = (int)Math.Round(e.NewValue);
        VadeLabel.Text = vade + "ay";
	}
    private async void Hesapla_Clicked(object sender, EventArgs e)
	{
		if(KrediTuruPicker.SelectedIndex == -1)
		{
            await DisplayAlert("Uyarı", "Lütfen kredi türünü seçiniz.", "Tamam");
            return;
        }
        if (!double.TryParse(TutarEntry.Text, NumberStyles.Number,
            CultureInfo.CurrentCulture, out double tutar) || tutar <= 0)
        {
            await DisplayAlert("Uyarı", "Geçerli bir kredi tutarı giriniz.", "Tamam");
            return;
        }

        
        if (!double.TryParse(FaizEntry.Text, NumberStyles.Number,
            CultureInfo.CurrentCulture, out double faiz) || faiz < 0)
        {
            await DisplayAlert("Uyarı", "Geçerli bir faiz oranı giriniz.", "Tamam");
            return;
        }

        
        string krediTuru = KrediTuruPicker.SelectedItem.ToString();

        int vade = (int)Math.Round(VadeSlider.Value);

        
        double aylikFaiz = faiz / 1200;

        double aylikTaksit;

        
        if (aylikFaiz == 0)
        {
            aylikTaksit = tutar / vade;
        }
        else
        {
            double katsayi = Math.Pow(1 + aylikFaiz, vade);

            aylikTaksit = tutar * aylikFaiz * katsayi / (katsayi - 1);
        }

        double toplamOdeme = aylikTaksit * vade;

        
        SonucLabel.Text =
            $"Kredi Türü: {krediTuru}\n" +
            $"Aylık Taksit: {aylikTaksit.ToString("N2", CultureInfo.CurrentCulture)} TL\n" +
            $"Toplam Geri Ödeme: {toplamOdeme.ToString("N2", CultureInfo.CurrentCulture)} TL";
    }
}
