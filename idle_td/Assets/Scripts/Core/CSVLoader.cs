using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace IdleTD.Core
{
    /// <summary>
    /// Loads CSV balance files from the Balance/ folder and caches them as BalanceTables.
    /// In Editor: reads from {ProjectRoot}/Balance/.
    /// In Builds: reads from StreamingAssets/Balance/.
    /// Call LoadAll() at bootstrap to preload all tables, or Load() for individual files.
    /// </summary>
    public static class CSVLoader
    {
        private static readonly Dictionary<string, BalanceTable> _cache = new();

        /// <summary>
        /// Gets the base path for balance CSV files depending on the runtime context.
        /// </summary>
        public static string BalancePath
        {
            get
            {
#if UNITY_EDITOR
                // In editor, read from project root Balance/ folder
                return Path.Combine(Application.dataPath, "..", "Balance");
#else
                // In builds, read from StreamingAssets/Balance/
                return Path.Combine(Application.streamingAssetsPath, "Balance");
#endif
            }
        }

        /// <summary>
        /// Loads a single CSV file by name (without extension) and caches it.
        /// Returns the parsed BalanceTable.
        /// </summary>
        public static BalanceTable Load(string fileName)
        {
            if (_cache.TryGetValue(fileName, out var cached))
                return cached;

            string filePath = Path.Combine(BalancePath, fileName + ".csv");
            if (!File.Exists(filePath))
            {
                Debug.LogError($"[CSVLoader] Balance file not found: {filePath}");
                return null;
            }

            string content = File.ReadAllText(filePath);
            var table = Parse(fileName, content);
            _cache[fileName] = table;
            return table;
        }

        /// <summary>
        /// Parses CSV content into a BalanceTable. Useful for testing with in-memory CSV strings.
        /// </summary>
        public static BalanceTable Parse(string fileName, string csvContent)
        {
            var lines = csvContent.Split('\n');
            string[] headers = null;
            var rows = new List<string[]>();

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();

                // Skip empty lines and comments
                if (string.IsNullOrEmpty(line) || line.StartsWith("#"))
                    continue;

                var fields = ParseCSVLine(line);

                if (headers == null)
                {
                    headers = fields;
                    continue;
                }

                rows.Add(fields);
            }

            if (headers == null)
            {
                Debug.LogError($"[CSVLoader] CSV file '{fileName}' has no header row.");
                return null;
            }

            return new BalanceTable(fileName, headers, rows);
        }

        /// <summary>
        /// Loads all CSV files in the Balance/ directory and caches them.
        /// </summary>
        public static void LoadAll()
        {
            string path = BalancePath;
            if (!Directory.Exists(path))
            {
                Debug.LogWarning($"[CSVLoader] Balance directory not found: {path}");
                return;
            }

            var files = Directory.GetFiles(path, "*.csv");
            foreach (var file in files)
            {
                string name = Path.GetFileNameWithoutExtension(file);
                if (!_cache.ContainsKey(name))
                    Load(name);
            }

            Debug.Log($"[CSVLoader] Loaded {_cache.Count} balance tables.");
        }

        /// <summary>
        /// Retrieves a previously loaded BalanceTable by name. Returns null if not loaded.
        /// </summary>
        public static BalanceTable Get(string fileName)
        {
            if (_cache.TryGetValue(fileName, out var table))
                return table;

            // Try loading it on demand
            return Load(fileName);
        }

        /// <summary>
        /// Clears all cached tables. Use when reloading balance data or in tests.
        /// </summary>
        public static void ClearCache()
        {
            _cache.Clear();
        }

        /// <summary>
        /// Reloads a specific table from disk, replacing the cached version.
        /// </summary>
        public static BalanceTable Reload(string fileName)
        {
            _cache.Remove(fileName);
            return Load(fileName);
        }

        /// <summary>
        /// Parses a single CSV line, handling quoted fields with commas inside them.
        /// </summary>
        private static string[] ParseCSVLine(string line)
        {
            var fields = new List<string>();
            bool inQuotes = false;
            int fieldStart = 0;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    fields.Add(ExtractField(line, fieldStart, i));
                    fieldStart = i + 1;
                }
            }

            // Add the last field
            fields.Add(ExtractField(line, fieldStart, line.Length));
            return fields.ToArray();
        }

        private static string ExtractField(string line, int start, int end)
        {
            string field = line.Substring(start, end - start).Trim();
            // Remove surrounding quotes if present
            if (field.Length >= 2 && field[0] == '"' && field[field.Length - 1] == '"')
                field = field.Substring(1, field.Length - 2);
            return field;
        }
    }
}
