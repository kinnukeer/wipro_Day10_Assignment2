// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
using DesignPatterns.Observer;
using DesignPatterns.Singleton;

class Program
{
    static void Main(string[] args)
    {
        // Singleton Logger demo
        Logger.Instance.Log("Application started.");
        Logger.Instance.Log("Performing some task...");

        // Observer WeatherStation demo
        var station = new WeatherStation();
        var display1 = new WeatherDisplay("Main");
        var display2 = new WeatherDisplay("Secondary");

        station.Register(display1);
        station.Register(display2);

        station.SetTemperature(25.5f);
        station.SetTemperature(30.0f);

        station.Unregister(display2);
        station.SetTemperature(28.0f);

        Logger.Instance.Log("Application finished.");
    }
}

