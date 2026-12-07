namespace BSM352_Odev2.Pages;

public partial class RenkSecici : ContentPage
{
	public RenkSecici()
	{
		InitializeComponent();
        RenkGuncelle();
    }
    private void RGBSlider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        RenkGuncelle();
    }
    private void RenkGuncelle()
    {
        int red = (int)Math.Round(RedSlider.Value);
        int green = (int)Math.Round(GreenSlider.Value);
        int blue = (int)Math.Round(BlueSlider.Value);

        RedLabel.Text = red.ToString();
        GreenLabel.Text = green.ToString();
        BlueLabel.Text = blue.ToString();

        Color secilenRenk = Color.FromRgb(red, green, blue);
        RenkOnizleme.Color = secilenRenk;
        this.BackgroundColor = secilenRenk;

        
        string hex = $"#{red:X2}{green:X2}{blue:X2}";

        HexLabel.Text = hex;
    }
    private async void Kopyala_Clicked(object sender, EventArgs e)
    {
        await Clipboard.SetTextAsync(HexLabel.Text);

        await DisplayAlert("Bilgi", "Renk kodu kopyalandı.", "Tamam");
    }

    
    private void RastgeleRenk_Clicked(object sender, EventArgs e)
    {
        Random rastgele = new Random();

        RedSlider.Value = rastgele.Next(0, 256);
        GreenSlider.Value = rastgele.Next(0, 256);
        BlueSlider.Value = rastgele.Next(0, 256);

        RenkGuncelle();
    }
}