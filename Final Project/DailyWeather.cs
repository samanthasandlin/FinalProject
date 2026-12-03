public class DailyWeather
{
    public string Date { get; set; }
    public double High { get; set; }
    public double Low { get; set; }
    public int Rain { get; set; }
    public double Wind { get; set; }
    public string Recommendation { get; private set; } = "";
    public string Reason { get; private set; } = "";

    // Constructor stores the weather for one date.
    public DailyWeather(string date, double high, double low, int rain, double wind)
    {
        Date = date;
        High = high;
        Low = low;
        Rain = rain;
        Wind = wind;
    }

    public void Evaluate(double minTemp, double maxTemp, int maxRain, double maxWind)
    {
        if (Low >= minTemp && High <= maxTemp && Rain <= maxRain && Wind <= maxWind)
        {
            Recommendation = "Recommended";
            Reason = "All weather preferences are met.";
        }
        else if (Low < minTemp - 5 || High > maxTemp + 5 ||
                 Rain > maxRain + 10 || Wind > maxWind + 5)
        {
            Recommendation = "Not Recommended";
            Reason = "Outside acceptable tolerances: ";
            if (Low < minTemp - 5) Reason += "low temperature; ";
            if (High > maxTemp + 5) Reason += "high temperature; ";
            if (Rain > maxRain + 10) Reason += "rain probability; ";
            if (Wind > maxWind + 5) Reason += "wind speed; ";
        }
        else
        {
            Recommendation = "Acceptable";
            Reason = "Slightly outside preferences: ";
            if (Low < minTemp) Reason += "low temperature; ";
            if (High > maxTemp) Reason += "high temperature; ";
            if (Rain > maxRain) Reason += "rain probability; ";
            if (Wind > maxWind) Reason += "wind speed; ";
        }
    }
}