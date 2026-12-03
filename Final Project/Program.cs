using System.Text.Json;

HttpClient client = new HttpClient();
Console.WriteLine("SMART OUTDOOR ACTIVITY PLANNER");
Console.WriteLine("Weather data provider: Open-Meteo");

while (true)
{
    // 1. Select a predefined location.
    Console.WriteLine("\nSelect a location:");
    Console.WriteLine("1. Norman, Oklahoma");
    Console.WriteLine("2. Dallas, Texas");
    Console.WriteLine("3. Denver, Colorado");
    Console.Write("Enter your choice (0 to exit): ");
    int choice = Convert.ToInt32(Console.ReadLine());
    string location;
    string timezone;
    double lat, lon;

    if (choice == 0) break;
    if (choice == 1)
    {
        location = "Norman, Oklahoma";
        lat = 35.22; lon = -97.44;
        timezone = "America%2FChicago";
    }
    else if (choice == 2)
    {
        location = "Dallas, Texas";
        lat = 32.78; lon = -96.80;
        timezone = "America%2FChicago";
    }
    else if (choice == 3)
    {
        location = "Denver, Colorado";
        lat = 39.74; lon = -104.99;
        timezone = "America%2FDenver";
    }
    else
    {
        Console.WriteLine("Invalid location. Please choose 1, 2, or 3.");
        continue;
    }

    // 2. Collect and validate the user's preferences.
    Console.Write("Enter your outdoor activity: ");
    string activity = Console.ReadLine() ?? "";
    if (activity.Trim() == "")
    {
        Console.WriteLine("Please enter an activity name.");
        continue;
    }
    Console.Write("Preferred minimum temperature (F): ");
    double minTemp = Convert.ToDouble(Console.ReadLine());
    Console.Write("Preferred maximum temperature (F): ");
    double maxTemp = Convert.ToDouble(Console.ReadLine());
    Console.Write("Maximum precipitation probability (%): ");
    int maxRain = Convert.ToInt32(Console.ReadLine());
    Console.Write("Maximum wind speed (mph): ");
    double maxWind = Convert.ToDouble(Console.ReadLine());

    if (minTemp > maxTemp)
    {
        Console.WriteLine("Invalid temperature range: minimum cannot exceed maximum.");
        continue;
    }
    if (maxRain < 0 || maxRain > 100)
    {
        Console.WriteLine("Invalid precipitation probability: enter 0 to 100.");
        continue;
    }
    if (maxWind < 0)
    {
        Console.WriteLine("Invalid wind speed: enter zero or greater.");
        continue;
    }

    // 3. Retrieve seven forecast days in Fahrenheit and mph.
    string url = FormattableString.Invariant(
        $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&daily=temperature_2m_max,temperature_2m_min,precipitation_probability_max,wind_speed_10m_max&temperature_unit=fahrenheit&wind_speed_unit=mph&timezone={timezone}&forecast_days=7");
    Console.WriteLine("\nRetrieving weather forecast...");
    string json = await client.GetStringAsync(url);
    WeatherResponse? report = JsonSerializer.Deserialize<WeatherResponse>(json);
    if (report == null || report.daily == null)
    {
        Console.WriteLine("No daily weather data was returned. Please try again.");
        continue;
    }

    // 4. Extract the parallel arrays from the JSON response.
    string[] dates = report.daily.time;
    double[] highs = report.daily.temperature_2m_max;
    double[] lows = report.daily.temperature_2m_min;
    int[] rain = report.daily.precipitation_probability_max;
    double[] winds = report.daily.wind_speed_10m_max;
    if (dates.Length != 7 || highs.Length != 7 || lows.Length != 7 ||
        rain.Length != 7 || winds.Length != 7)
    {
        Console.WriteLine("Incomplete forecast. Please try again.");
        continue;
    }

    // 5. Build an array of DailyWeather objects and evaluate each day.
    DailyWeather[] forecasts = new DailyWeather[7];
    int recommended = 0, acceptable = 0, notRecommended = 0;
    Console.WriteLine("Evaluating your preferences...");
    List<string> lines = new List<string>();
    lines.Add("SMART OUTDOOR ACTIVITY PLANNER - RECOMMENDATION REPORT");
    lines.Add($"Location: {location}");
    lines.Add($"Activity: {activity}");
    lines.Add($"Preferences: {minTemp:F1} to {maxTemp:F1} F; rain <= {maxRain}%; wind <= {maxWind:F1} mph");
    lines.Add("Acceptable tolerances: 5 F, 10 percentage points rain, 5 mph wind.");
    lines.Add("");
    lines.Add($"{"Date",-12}{"High/Low (F)",-18}{"Rain (%)",-12}{"Wind (mph)",-13}Result");
    for (int i = 0; i < forecasts.Length; i++)
    {
        forecasts[i] = new DailyWeather(dates[i], highs[i], lows[i], rain[i], winds[i]);
        forecasts[i].Evaluate(minTemp, maxTemp, maxRain, maxWind);
        DailyWeather day = forecasts[i];
        if (day.Recommendation == "Recommended") recommended++;
        else if (day.Recommendation == "Acceptable") acceptable++;
        else notRecommended++;
        string temperatures = $"{day.High:F1} / {day.Low:F1}";
        lines.Add($"{day.Date,-12}{temperatures,-18}{day.Rain,-12}{day.Wind,-13:F1}{day.Recommendation}");
    }
    lines.Add("\nReasons:");
    foreach (DailyWeather day in forecasts)
    {
        lines.Add($"{day.Date}: {day.Recommendation} - {day.Reason}");
    }
    lines.Add("\nRecommendation Summary");
    lines.Add($"Recommended: {recommended} days");
    lines.Add($"Acceptable: {acceptable} days");
    lines.Add($"Not Recommended: {notRecommended} days");
    lines.Add("Weather data provider: Open-Meteo (https://open-meteo.com/)");
    lines.Add("Forecasts and recommendations are estimates, not safety guarantees.");

    // 6. Display and optionally save the same report.
    foreach (string line in lines) Console.WriteLine(line);
    Console.Write("\nWould you like to save this report? (Y/N): ");
    string save = (Console.ReadLine() ?? "").Trim().ToUpper();
    if (save == "Y")
    {
        File.WriteAllLines("WeatherReport.txt", lines);
        Console.WriteLine($"Report saved to {Path.GetFullPath("WeatherReport.txt")}");
    }
    Console.Write("Would you like to evaluate another activity? (Y/N): ");
    string again = (Console.ReadLine() ?? "").Trim().ToUpper();
    if (again != "Y") break;
}
Console.WriteLine("Thank you for using the Outdoor Activity Planner.");
Console.WriteLine("Weather data provider: Open-Meteo");



