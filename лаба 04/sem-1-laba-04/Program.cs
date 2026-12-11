
using System;
using System.IO;
using System.Collections.Generic;

class LogEntry
{
    public DateTime Timestamp;
    public string Level;
    public string Category;
    public string Message;
}

class Program
{
    static void Main()
    {
        string[] lines = File.ReadAllLines("event_server.log");
        Console.WriteLine("Количество записей:" + lines.Length);
        LogEntry[] entry = ParseLog(lines);
        Console.WriteLine("Введите уровень:");
        string level = Console.ReadLine();
        LogEntry[] result = FilterByLevel(entry, level);
        Console.WriteLine("Найдено записей: "+ result.Length);
        Console.WriteLine(GetServerStatus(entry));
    }
    static LogEntry[] ParseLog(string[] lines)
    {
        List<LogEntry> result = new List<LogEntry>();
        for (int i = 0; i < lines.Length; i++)
        {
            LogEntry entry = new LogEntry();
            entry.Timestamp = DateTime.Parse(lines[i].Substring(0, 23));
            int firstOpenBracket = lines[i].IndexOf('[');
            int firstCloseBracket = lines[i].IndexOf(']');

            entry.Level = lines[i].Substring(firstOpenBracket + 1, firstCloseBracket - firstOpenBracket - 1); 
            int secondOpenBracket = lines[i].IndexOf("[", firstCloseBracket + 1);
            int secondCloseBacket = lines[i].IndexOf("]", secondOpenBracket);

            entry.Category = lines[i].Substring(secondOpenBracket + 1, secondCloseBacket - secondOpenBracket - 1);
            entry.Message = lines[i].Substring(secondCloseBacket + 2);

            result.Add(entry);
        }
        return result.ToArray();
    }
    static LogEntry[] FilterByLevel(LogEntry[] entry, string level)
    {
        List<LogEntry> result = new List<LogEntry>();
        for (int i = 0; i < entry.Length; i++)
        {
            if (entry[i].Level == level)
            {
                result.Add(entry[i]);
            }
        }
        return result.ToArray();
    }
    static LogEntry[] FilterByCategory(LogEntry[] entry, string category)
    {
        List<LogEntry> result = new List<LogEntry>();
        for (int i = 0; i < entry.Length; i++)
        {
            if (entry[i].Category == category)
            {
                result.Add(entry[i]);
            }
        }
        return result.ToArray();
    }
    static LogEntry[] Search(LogEntry[] entry, string text)
    {
        List<LogEntry> result = new List<LogEntry>();
        for (int i = 0; i < entry.Length; i++)
        {
            if (entry[i].Message.ToLower().Contains(text.ToLower())) 
            {
                result.Add(entry[i]);
            }
        }
        return result.ToArray();
    }
    static int CountByLevel(LogEntry[] entry, string level)
    {
        int count = 0;
        for (int i = 0; i < entry.Length; i++)
        {
            if (entry[i].Level == level)
            {
                count++;
            }
        }
        return count;
    }
    static string GetServerStatus(LogEntry[] entry)
    {
        for (int i = 0; i < entry.Length; i++)
        {
            if (entry[i].Level == "Fatal" && entry[i].Category == "Server")
            {
                return "КРИТИЧЕСКАЯ ОШИБКА: сервер закрыт.";
            }
        }
        for (int i = 0; i < entry.Length; i++)
        {
            if (entry[i].Level == "Error")
            {
                return "Имеются ошибки: требуется проверка.";
            }
        }
        return "Сервер работает штатно";
    }
}
    