
using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

public class Position
{
    public int X { get; set; }
    public int Y { get; set; }
}

public class SaveEntry
{
    public string Name { get; set; }
    public string File { get; set; }
    public string UpdatedAt { get; set; }
}

public class SaveData
{
    public string Character { get; set; }
    public string Map { get; set; }
    public Position Position { get; set; }
    public int Health { get; set; }
    public List<string> Inventory { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        string json = File.ReadAllText("index.json");

        List<SaveEntry> saves =
            JsonConvert.DeserializeObject<List<SaveEntry>>(json);

        foreach (SaveEntry entry in saves)
        {
            Console.WriteLine("Сохранение: " + entry.Name);

            SaveData data = LoadSave(entry.File);

            PrintSave(data);
        }
    }

    static SaveData LoadSave(string fileName)
    {
        string path = Path.Combine("saves", fileName);

        string json = File.ReadAllText(path);

        SaveData save = JsonConvert.DeserializeObject<SaveData>(json);

        return save;
    }

    static void PrintSave(SaveData save)
    {
        Console.WriteLine("Персонаж: " + save.Character);
        Console.WriteLine("Карта: " + save.Map);

        Console.WriteLine("Координата X: " + save.Position.X);
        Console.WriteLine("Координата Y: " + save.Position.Y);

        Console.WriteLine("Здоровье: " + save.Health);

        Console.WriteLine("Инвентарь:");

        foreach (string item in save.Inventory)
        {
            Console.WriteLine(item);
        }
    }

    static SaveEntry FindByName(List<SaveEntry> saves, string name)
    {
        foreach (SaveEntry save in saves)
        {
            if (save.Name == name)
            {
                return save;
            }
        }

        return null;
    }

    static void SaveGame(SaveData save, string fileName)
    {
        string path = Path.Combine("saves", fileName);

        string json = JsonConvert.SerializeObject(save, Formatting.Indented);

        File.WriteAllText(path, json);
    }

    static void SaveIndex(List<SaveEntry> saves)
    {
        string json = JsonConvert.SerializeObject(saves, Formatting.Indented);

        File.WriteAllText("index.json", json);
    }

    static void CreateBackup(string fileName)
    {
        string source = Path.Combine("saves", fileName);

        string backup = Path.Combine("backups", fileName);

        File.Copy(source, backup, true);
    }

    static void RestoreBackup(string fileName)
    {
        string source = Path.Combine("backups", fileName);

        string destination = Path.Combine("saves", fileName);

        File.Copy(source, destination, true);
    }

    static void DeleteSave(List<SaveEntry> saves, string name)
    {
        SaveEntry save = FindByName(saves, name);

        if (save == null)
        {
            Console.WriteLine("Сохранение не найдено");
            return;
        }

        string path = Path.Combine("saves", save.File);

        File.Delete(path);

        saves.Remove(save);

        SaveIndex(saves);
    }
}
