
using FDSApp.Services;
using Microcharts;
using SkiaSharp;

namespace FDSApp.Views;

public partial class NewPage1 : ContentPage
{
    private readonly ApiServices _apiService;

    ChartEntry[] entries = new[]
        {
            new ChartEntry(112)
            {
                Label = "Time",
                ValueLabel = "112",
                Color = SKColor.Parse("#2c3e50")
            },
            new ChartEntry(648)
            {
                Label = "Time",
                ValueLabel = "648",
                Color = SKColor.Parse("#77d065")
            },
            new ChartEntry(428)
            {
                Label = "Time",
                ValueLabel = "428",
                Color = SKColor.Parse("#b455b6")
            },
            new ChartEntry(214)
            {
                Label = "Time",
                ValueLabel = "214",
                Color = SKColor.Parse("#3498db")
            }
        };
    public NewPage1()
	{
		InitializeComponent();
        _apiService = new ApiServices();

        chartView.Chart = new LineChart
        {
            Entries = entries
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            
            var (data1, data2, data3, data4, data5) = await _apiService.EachData();

           
            LabelData1.Text = $"Data 1: Id={data1.Id}, Sensor1={data1.Sensor1}";
            LabelData2.Text = $"Data 2: Id={data2.Id}, Sensor1={data2.Sensor1}";
            LabelData3.Text = $"Data 3: Id={data3.Id}, Sensor1={data3.Sensor1}";
            LabelData4.Text = $"Data 4: Id={data4.Id}, Sensor1={data4.Sensor1}";
            LabelData5.Text = $"Data 5: Id={data5.Id}, Sensor1={data5.Sensor1}";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}