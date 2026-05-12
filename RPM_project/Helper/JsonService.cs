using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using GameDatabase.Model;

namespace GameDatabase.Helper
{
    public static class JsonService
    {
        private static readonly string FilePath = "games.json";

        public static List<Game> LoadGames()
        {
            if (!File.Exists(FilePath))
                return new List<Game>();

            string json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<Game>>(json) ?? new List<Game>();
        }

        public static void SaveGames(List<Game> games)
        {
            string json = JsonSerializer.Serialize(games, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }
    }
}