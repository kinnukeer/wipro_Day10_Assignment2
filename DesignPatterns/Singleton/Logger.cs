using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.Singleton
{
    /// Logger implemented as a Singleton.
    /// Ensures only one instance exists globally.
    /// </summary>
    public sealed class Logger
    {
        private static readonly Logger _instance = new Logger();
        private Logger() { }
        public static Logger Instance => _instance;

        public void Log(string message)
        {
            Console.WriteLine($"[LOG]: {message}");
        }
    }

}
