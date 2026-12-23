
using System.Collections.Generic;

namespace QTE_OS.QuantumEngine
{
    public static class UniverseManager
    {
        public static UniverseData CreateUniverse()
        {
            UniverseData universe =
                UniverseGenerator.GenerateUniverse();

            bool stored =
                UniverseDatabase.AddUniverse(universe);

            if (!stored)
                return null;

            return universe;
        }

        public static List<UniverseData> GetUniverses()
        {
            return UniverseDatabase.GetAllUniverses();
        }

        public static UniverseData FindUniverse(string universeID)
        {
            return UniverseDatabase.FindUniverse(universeID);
        }

        public static int GetUniverseCount()
        {
            return UniverseDatabase.GetUniverseCount();
        }
    }
}
