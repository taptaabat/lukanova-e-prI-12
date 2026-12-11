using System;
using System.Globalization;

class Program
{
static void Main(string[] args)
    {
        ServerMonitor monitor = new ServerMonitor();
        monitor.DataReceived += OnDataReceived;
        monitor.Start();
        Console.WriteLine("Монитор запущен.");
        Console.WriteLine("Нажмите Enter для остановки.");
        Console.ReadLine();
        monitor.Stop();
    }
    static void OnDataReceived(double cpu, double ram, double temperature)
    {
        Console.WriteLine("CPU: " + cpu + "%");
        Console.WriteLine("RAM: " + ram + "%");
        Console.WriteLine("Температура: " + temperature + "°C");
    }
}