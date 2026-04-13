using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace PointUpdate.Models
{
    public class PointsHistory
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public string EncryptedContactNumber { get; set; } // This links to PersoInfo.EncryptedContactNumber

        public string Action { get; set; } // e.g., "Add", "Deduct"

        public int PointsChanged { get; set; }

        public int NewTotalPoints { get; set; }

        public DateTime Timestamp { get; set; }
        public bool IsSynced { get; set; } = false; // Default to false, indicating unsynced state
    }
}
