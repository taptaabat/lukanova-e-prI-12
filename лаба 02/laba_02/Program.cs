
using System;

class Program
{
    static void Main()
    {
        int players = 20;
        int maxPlayers = 100;
        int port = 25565;
        int memory = 8;
        bool maintenance = false;

        bool error = false;
        bool warning = false;

        if (players > maxPlayers)
        {
            Console.WriteLine("Ошибка: слишком много игроков!");
            error = true;
        }

        if (port < 1 || port > 65535)
        {
            Console.WriteLine("Ошибка: неправильный порт!");
            error = true;
        }

        if (memory < 2)
        {
            Console.WriteLine("Ошибка: недостаточно оперативной памяти!");
            error = true;
        }
        else if (memory < 4)
        {
            Console.WriteLine("Предупреждение: мало оперативной памяти!");
            warning = true;
        }

        if (maintenance == true)
        {
            Console.WriteLine("Предупреждение: сервер находится на обслуживании!");
            warning = true;
        }

        if (error == true)
        {
            Console.WriteLine("Запуск сервера невозможен!");
        }
        else if (warning == true)
        {
            Console.WriteLine("Сервер можно запустить, но есть предупреждения.");
        }
        else
        {
            Console.WriteLine("Сервер готов к запуску!");
        }
    }
}
