using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.Observer
{
    public class WeatherStation : ISubject
    {
        private readonly List<IObserver> _observers = new();
        private float _temperature;

        public void Register(IObserver observer) => _observers.Add(observer);
        public void Unregister(IObserver observer) => _observers.Remove(observer);

        public void SetTemperature(float temperature)
        {
            _temperature = temperature;
            NotifyObservers();
        }

        public void NotifyObservers()
        {
            foreach (var observer in _observers)
            {
                observer.Update(_temperature);
            }
        }
    }

}
