namespace BSM352_Odev2.Pages;

public partial class AnaSayfa : ContentPage
{
	public AnaSayfa()
	{
		InitializeComponent();
	}
	private async void KrediSayfasinaGit(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("///KrediHesaplama");

	}
	private async void VKISayfasinaGit(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("///VKIHesaplama");
	}
	private async void RenkSayfasinaGit(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("///RenkSecici");
	}
}