using System;
using SQLite;

namespace PointUpdate.Models
{
    public class PointsHistoryEntry
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public string ContactNumber { get; set; } // This links to PointTable.ContactNumber

        public string Action { get; set; } // e.g., "Add", "Deduct"

        public int PointsChanged { get; set; }

        public int NewTotalPoints { get; set; }

        public DateTime Timestamp { get; set; }
    }
}