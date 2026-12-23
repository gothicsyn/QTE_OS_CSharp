
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using QTE_OS.Core;

namespace QTE_OS.QuantumEngine
{
    public static class UniverseDatabase
    {
        private static readonly string DataDirectory =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "QTE_OS",
                "Data");

        private static readonly string DatabaseFile =
            Path.Combine(DataDirectory, "universes.json");

        private static readonly List<UniverseData> Universes = new();

        // LOAD THE DATABASE WHEN FIRST ACCESSED

        static UniverseDatabase()
        {
            LoadDatabase();
        }

        // LOAD EXISTING UNIVERSES

        private static void LoadDatabase()
        {
            try
            {
                Directory.CreateDirectory(DataDirectory);

                if (!File.Exists(DatabaseFile))
                {
                    SystemLog.Write(
                        "DATABASE",
                        "NEW UNIVERSE DATABASE INITIALISED.");

                    return;
                }

                string json = File.ReadAllText(DatabaseFile);

                List<UniverseData>? loadedUniverses =
                    JsonSerializer.Deserialize<List<UniverseData>>(json);

                if (loadedUniverses != null)
                {
                    Universes.AddRange(
                        loadedUniverses.Where(u => u != null));
                }

                SystemLog.Write(
                    "DATABASE",
                    Universes.Count +
                    " UNIVERSE RECORDS LOADED.");
            }
            catch (Exception ex)
            {
                SystemLog.Write(
                    "DATABASE",
                    "DATABASE LOAD FAILED: " + ex.Message);
            }
        }

        // SAVE THE DATABASE

        private static bool SaveDatabase()
        {
            try
            {
                Directory.CreateDirectory(DataDirectory);

                string json = JsonSerializer.Serialize(
                    Universes,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                string temporaryFile = DatabaseFile + ".tmp";

                File.WriteAllText(temporaryFile, json);

                File.Move(
                    temporaryFile,
                    DatabaseFile,
                    true);

                return true;
            }
            catch (Exception ex)
            {
                SystemLog.Write(
                    "DATABASE",
                    "DATABASE SAVE FAILED: " + ex.Message);

                return false;
            }
        }

        // ADD A NEW UNIVERSE

        public static bool AddUniverse(UniverseData universe)
        {
            if (universe == null)
                return false;

            if (Universes.Any(
                u => u.UniverseID == universe.UniverseID))
            {
                return false;
            }

            Universes.Add(universe);

            if (!SaveDatabase())
            {
                Universes.Remove(universe);
                return false;
            }

            SystemLog.Write(
                "DATABASE",
                "UNIVERSE " + universe.UniverseID +
                " PERMANENTLY STORED.");

            return true;
        }

        // RETURN ALL UNIVERSES

        public static List<UniverseData> GetAllUniverses()
        {
            return new List<UniverseData>(Universes);
        }

        // FIND A SPECIFIC UNIVERSE

        public static UniverseData? FindUniverse(string universeID)
        {
            return Universes.FirstOrDefault(
                u => u.UniverseID == universeID);
        }

        // RETURN TOTAL UNIVERSE COUNT

        public static int GetUniverseCount()
        {
            return Universes.Count;
        }
    }
}
