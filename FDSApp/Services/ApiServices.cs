using FDSApp.Models;
using Newtonsoft.Json;

namespace FDSApp.Services
{
    public class ApiServices
    {
        private readonly HttpClient _httpClient;

        public ApiServices()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7277/api/FloodData");
        }

        public async Task<(FloodData data1, FloodData data2, FloodData data3, FloodData data4, FloodData data5)> EachData()
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync("/EachData");

                if (response.IsSuccessStatusCode)
                {
                    
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<dynamic>(jsonResponse);

                    
                    var data1 = JsonConvert.DeserializeObject<FloodData>(result.data1.ToString());
                    var data2 = JsonConvert.DeserializeObject<FloodData>(result.data2.ToString());
                    var data3 = JsonConvert.DeserializeObject<FloodData>(result.data3.ToString());
                    var data4 = JsonConvert.DeserializeObject<FloodData>(result.data4.ToString());
                    var data5 = JsonConvert.DeserializeObject<FloodData>(result.data5.ToString());

                    return (data1, data2, data3, data4, data5);
                }
                else
                {
                    throw new HttpRequestException($"Error fetching data: {response.ReasonPhrase}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching flood data, first", ex);
            }
        }

    }
}
