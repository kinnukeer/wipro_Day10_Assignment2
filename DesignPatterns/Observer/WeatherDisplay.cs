using DesignPatterns.Singleton;
using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.Observer
{
    public class WeatherDisplay : IObserver
    {
        private readonly string _name;

        public WeatherDisplay(string name)
        {
            _name = name;
        }

        public void Update(float temperature)
        {
            // Use Logger Singleton here
            Logger.Instance.Log($"{_name} display: Current temperature is {temperature}°C");
        }
    }

}
