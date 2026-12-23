
using System;

namespace QTE_OS.QuantumEngine
{
    public class UniverseData
    {
        public string UniverseID { get; set; } = "";

        public int Integrity { get; set; }

        public int Population { get; set; }

        public int BranchNumber { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsConnected { get; set; }

        public string Status { get; set; } = "UNSCANNED";
    }
}
