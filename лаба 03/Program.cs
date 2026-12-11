
using System;
using System.IO;

public class Program
{
    public static void BuildReport(string[] lines)
    {
        string name = "";
        string winner = "";
        string item = "";
        string team = "";

        int points = 0;
        int reward = 0;
        int warnings = 0;
        int errors = 0;

        DateTime date = DateTime.MinValue;
        bool started = false;

        for (int i = 0; i < lines.Length; i++)
        {
            string s = lines[i];

            if (s.Contains("Событие началось:"))
            {
                started = true;
                date = DateTime.Parse(s.Substring(0, 10));

                string marker = "Событие началось:";
                int a = s.IndexOf(marker) + marker.Length;
                name = s.Substring(a).Trim();
            }

            if (started == true)
            {
                if (s.Contains("[Warning]"))
                    warnings++;

                if (s.Contains("[Error]"))
                    errors++;

                if (s.Contains("объявлены победителями события"))
                {
                    int a = s.IndexOf("] ") + 2;
                    int b = s.IndexOf(" объявлены победителями");

                    winner = s.Substring(a, b - a);
                }

                if (winner != "" && s.Contains(winner + " получили "))
                {
                    string marker = winner + " получили ";
                    int a = s.IndexOf(marker) + marker.Length;
                    int b = s.IndexOf(" очков события");

                    if (b != -1)
                        points = int.Parse(s.Substring(a, b - a));
                }

                if (s.Contains("получили ивентовый предмет:"))
                {
                    string marker = "получили ивентовый предмет:";
                    int a = s.IndexOf(marker) + marker.Length;

                    item = s.Substring(a).Trim();
                }

                if (s.Contains(" получили утешительную награду:"))
                {
                    string marker = " получили утешительную награду:";

                    int a = s.IndexOf("] ") + 2;
                    int b = s.IndexOf(marker);

                    team = s.Substring(a, b - a);

                    a = b + marker.Length;
                    b = s.IndexOf(" очков", a);

                    if (b != -1)
                        reward = int.Parse(s.Substring(a, b - a).Trim());
                }

                if (s.Contains("\" закрыто"))
                    break;
            }
        }

        Console.WriteLine("# Итоги события: " + name);
        Console.WriteLine();
        Console.WriteLine("Дата: " + date.ToString("dd.MM.yyyy"));
        Console.WriteLine("Победитель: " + winner);
        Console.WriteLine("Очки победителя: " + points);
        Console.WriteLine("Ивентовый предмет: " + item);
        Console.WriteLine("Утешительная награда " + team + ": " + reward + " очков");
        Console.WriteLine("Предупреждений во время события: " + warnings);
        Console.WriteLine("Ошибок во время события: " + errors);
    }

    public static void Main()
    {
        string[] lines = File.ReadAllLines("event_server.log");

        BuildReport(lines);
    }
}
