
using System;
using System.Security.Cryptography;

namespace QTE_OS.QuantumEngine
{
    public static class UniverseGenerator
    {
        private const int UniverseNumberLength = 8;

        public static string GenerateUniverseID()
        {
            int universeNumber =
                RandomNumberGenerator.GetInt32(1, 100_000_000);

            return universeNumber
                .ToString()
                .PadLeft(UniverseNumberLength, '0');
        }

        public static UniverseData GenerateUniverse()
        {
            UniverseData universe = new UniverseData();

            universe.UniverseID = GenerateUniverseID();

            universe.Integrity =
                RandomNumberGenerator.GetInt32(85, 101);

            universe.Population =
                RandomNumberGenerator.GetInt32(1_000_000, int.MaxValue);

            universe.BranchNumber =
                RandomNumberGenerator.GetInt32(1, 100_001);

            universe.CreatedAt = DateTime.Now;

            universe.IsConnected = false;

            universe.Status = "GENERATED";

            return universe;
        }
    }
}
