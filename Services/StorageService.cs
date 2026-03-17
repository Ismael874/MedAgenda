using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using MedAgenda.Models;

namespace MedAgenda.Services
{
    public static class StorageService
    {
        private static readonly string DataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        private static readonly string FilePath = Path.Combine(DataDir, "meddata.json");

        public static List<Measurement> Load()
        {
            try
            {
                if (!Directory.Exists(DataDir)) Directory.CreateDirectory(DataDir);
                if (!File.Exists(FilePath)) return new List<Measurement>();
                var json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<List<Measurement>>(json) ?? new List<Measurement>();
            }
            catch
            {
                return new List<Measurement>();
            }
        }

        public static void Save(List<Measurement> items)
        {
            if (!Directory.Exists(DataDir)) Directory.CreateDirectory(DataDir);
            var json = JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }

        public static void Add(Measurement m)
        {
            var list = Load();
            list.Add(m);
            Save(list);
        }
    }
}
