using System.IO;
using System.Text.Json; // Uses System.Text.Json

namespace libCreator
{
    public class AppSettings
    {
        public string SourcePath { get; set; } = "";
        public string ProjectPath { get; set; } = "";
        public string DestPath { get; set; } = "";
        public bool CopyToDest { get; set; } = true;
        public bool SaveToTxt { get; set; } = false;

        private static string FilePath = "settings.json";

        public static void Save(AppSettings settings)
        {
            // Modern JSON serialization
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(settings, options);
            File.WriteAllText(FilePath, json);
        }

        public static AppSettings Load()
        {
            if (!File.Exists(FilePath)) return new AppSettings();
            try
            {
                string json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
            catch
            {
                // Return defaults if file is corrupted
                return new AppSettings();
            }
        }
    }
}