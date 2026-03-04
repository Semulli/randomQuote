using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace MauiPractices;

public partial class MainPage : ContentPage
{

	List<string> quotes = new List<string>();



	public MainPage()
	{
		InitializeComponent();
	}
	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await LoadMauiAsset();
	}


	async Task LoadMauiAsset()
	{
		using var stream = await FileSystem.OpenAppPackageFileAsync("quotes.txt");
		using var reader = new StreamReader(stream);

		while (reader.Peek() != -1)
		{
			var line = reader.ReadLine();
			if (!string.IsNullOrWhiteSpace(line))
				quotes.Add(line);
		}
	}
	private void btnGenerateQuote_Clicked(object sender, EventArgs e)
	{
		var random = new Random();

		var startColor = new Color(
			(float)random.NextDouble(),
			(float)random.NextDouble(),
			(float)random.NextDouble()
		);

		var endColor = new Color(
			(float)random.NextDouble(),
			(float)random.NextDouble(),
			(float)random.NextDouble()
		);

		var colors = ColorUtility.ColorControls.GetColorGradient(startColor, endColor, 3);

		float stopOffset = 0f;
		var stops = new GradientStopCollection();

		float step = 1f / (colors.Count - 1);

		foreach (var c in colors)
		{
			stops.Add(new GradientStop(c, stopOffset));
			stopOffset += step;
		}

		backgroundColor.Background = new LinearGradientBrush(stops, new Point(0, 0), new Point(1, 1));
		int index = random.Next(quotes.Count);
		quote.Text = quotes[index];
	}
}