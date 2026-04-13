using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace PointUpdate.Models
{
    public class PersonInfo
    {

        public string Name { get; set; }

        [MaxLength(10), PrimaryKey]
        public string ContactNumber { get; set; }

        [Unique]
        public string EncryptedContactNumber { get; set; }

        public int Points { get; set; } = 0; // Default to 0
    }
}
