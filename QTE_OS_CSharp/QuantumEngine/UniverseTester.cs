
using System;

namespace QTE_OS.QuantumEngine
{
    public static class UniverseTester
    {
        public static void RunTest()
        {
            Console.WriteLine("QUANTUM ENGINE TEST");
            Console.WriteLine("===================");

            for (int i = 0; i < 5; i++)
            {
                UniverseData universe =
                    UniverseGenerator.GenerateUniverse();

                Console.WriteLine();

                Console.WriteLine(
                    "UNIVERSE ID: " + universe.UniverseID);

                Console.WriteLine(
                    "INTEGRITY: " + universe.Integrity + "%");

                Console.WriteLine(
                    "POPULATION: " + universe.Population);

                Console.WriteLine(
                    "BRANCH: " + universe.BranchNumber);

                Console.WriteLine(
                    "STATUS: " + universe.Status);
            }
        }
    }
}
