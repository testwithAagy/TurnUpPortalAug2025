
using System;
using System.IO;
using Newtonsoft.Json.Linq;

namespace TurnUpPortalPageObjectModel.Utilities
{
    public class ConfigReader
    {
        private static JObject configData;

        // Load the JSON file into memory
        public static void LoadConfig()
        {
            string jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestData.json");

            // If file not found in bin folder, check project root (3 levels up)
            if (!File.Exists(jsonFilePath))
            {
                string projectRoot = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\");
                jsonFilePath = Path.Combine(projectRoot, "TestData.json");
            }

            // Throw exception if still not found
            if (!File.Exists(jsonFilePath))
                throw new FileNotFoundException($"Could not find TestData.json. Tried path: {jsonFilePath}");

            string jsonText = File.ReadAllText(jsonFilePath);
            configData = JObject.Parse(jsonText);
        }

        // Get value by key path, e.g. "Credentials.Username"
        public static string GetValue(string keyPath)
        {
            if (configData == null)
                LoadConfig();

            return configData.SelectToken(keyPath)?.ToString()
                   ?? throw new Exception($"Key '{keyPath}' not found in TestData.json");
        }

        //Method to get timeout values
        public static int GetTimeout(string timeoutKey)
        {
            if (configData == null)
                LoadConfig();

            JToken token = configData.SelectToken($"Timeouts.{timeoutKey}");
            if (token == null)
                throw new Exception($"Timeout '{timeoutKey}' not found in TestData.json");

            return (int)token;
        }

    }
}

