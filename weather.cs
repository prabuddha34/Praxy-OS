
using System;
using System.Text.Json;
using Cosmos.Network.Http;
using Cosmos.Kernel.System.Network;

namespace Project1
{
    public static class weather
    {
        public static void Show()
        {
            try
            {
                Console.WriteLine("========== NETWORK CHECK ==========");

                Console.WriteLine("Network devices: " +
                    NetworkManager.DeviceCount);

                if (NetworkManager.DeviceCount == 0)
                {
                    Console.WriteLine("No network adapter found!");
                    return;
                }

                Console.WriteLine("Adapter: " + NetworkManager.Name);
                Console.WriteLine("Link: " + NetworkManager.LinkUp);

                Console.WriteLine("===================================");

                Console.Write("Enter city: ");
                string city = Console.ReadLine() ?? "";

                if (city == "")
                {
                    Console.WriteLine("City cannot be empty!");
                    return;
                }

                using Cosmos.Network.Http.HttpClient client =
                    new Cosmos.Network.Http.HttpClient();

                // STEP 1: Get city coordinates

                string url = "https://geocoding-api.open-meteo.com/v1/search?name=" +
                             Uri.EscapeDataString(city) + "&count=1";

                Console.WriteLine("\nConnecting to geocoding API...");

                using var response = client.Get(url);

                Console.WriteLine("Geocoding request successful!");

                string geoData = response.Content.ReadAsString();

                using var geo = JsonDocument.Parse(geoData);

                if (!geo.RootElement.TryGetProperty(
                    "results", out JsonElement results) ||
                    results.GetArrayLength() == 0)
                {
                    Console.WriteLine("City not found!");
                    return;
                }

                JsonElement place = results[0];

                string name = place.GetProperty("name").GetString() ?? city;

                string lat = place.GetProperty("latitude").ToString();

                string lon = place.GetProperty("longitude").ToString();

                // STEP 2: Get weather information

                url = "https://api.open-meteo.com/v1/forecast?latitude=" +
                      lat + "&longitude=" + lon +
                      "&current=temperature_2m,relative_humidity_2m,wind_speed_10m";

                Console.WriteLine("Connecting to weather API...");

                using var weatherResponse = client.Get(url);

                Console.WriteLine("Weather request successful!");

                string weatherData =
                    weatherResponse.Content.ReadAsString();

                using var weather = JsonDocument.Parse(weatherData);

                JsonElement current =
                    weather.RootElement.GetProperty("current");

                // STEP 3: Display weather

                Console.WriteLine("\n========== WEATHER ==========");

                Console.WriteLine("City: " + name);

                Console.WriteLine("Temperature: " +
                    current.GetProperty("temperature_2m") + " C");

                Console.WriteLine("Humidity: " +
                    current.GetProperty("relative_humidity_2m") + "%");

                Console.WriteLine("Wind: " +
                    current.GetProperty("wind_speed_10m") + " km/h");

                Console.WriteLine("=============================");

            }
            catch (Exception ex)
            {
                Console.WriteLine("\nWeather error: " + ex.Message);
            }
        }
    }
}
