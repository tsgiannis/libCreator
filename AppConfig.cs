using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace libCreator
{
    public class AppConfig
    {
        public string ScanSourceFolder { get; set; } = "";
        public string TargetProjectFolder { get; set; } = "";

        // New: Checkbox state to enable copying
        public bool CopyFilesToProject { get; set; } = false;

        // New: The name of the folder to create inside the project (e.g., "ExternalLibs")
        public string LibSubFolder { get; set; } = "ExternalLibs";

        public List<string> Extensions { get; set; } = new List<string> { ".dll" };

        public static void Save(AppConfig config, string filename)
        {
            var serializer = new XmlSerializer(typeof(AppConfig));
            using (var writer = new StreamWriter(filename))
            {
                serializer.Serialize(writer, config);
            }
        }

        public static AppConfig Load(string filename)
        {
            if (!File.Exists(filename)) return new AppConfig();

            var serializer = new XmlSerializer(typeof(AppConfig));
            using (var reader = new StreamReader(filename))
            {
                return (AppConfig)serializer.Deserialize(reader);
            }
        }
    }
}
