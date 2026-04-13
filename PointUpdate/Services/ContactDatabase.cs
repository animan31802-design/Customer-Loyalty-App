using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PointUpdate.Models;
using SQLite;

namespace PointUpdate.Services
{
    public class ContactDatabase
    {
        static SQLiteAsyncConnection _database0;
        static SQLiteAsyncConnection _database;

        static async Task Init()
        {
            if (_database != null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "PointsDB.db");
            _database = new SQLiteAsyncConnection(dbPath);

            await _database.CreateTableAsync<PersonInfo>();
            await _database.CreateTableAsync<PointsHistory>();

        }
        static async Task MigrateInit()
        {
            if (_database0 != null)
                return;
            else
            {
                var dbPath0 = Path.Combine(FileSystem.AppDataDirectory, "YourApp.db");
                _database0 = new SQLiteAsyncConnection(dbPath0);

                await _database0.CreateTableAsync<PointTable>();
                await _database0.CreateTableAsync<PointsHistoryEntry>();
            }

            await Init();
        }
        public static async Task MigrateDatabase()
        {
            await MigrateInit();
            var oldContacts = await _database0.Table<PointTable>().ToListAsync();
            var newContacts = oldContacts.Select(c => new PersonInfo
            {
                Name = c.Name,
                ContactNumber = c.ContactNumber,
                Points = c.Points,
                EncryptedContactNumber = ContactEncryptor.Encrypt(c.ContactNumber)
            }).ToList();
            await _database.InsertAllAsync(newContacts);

            var oldHistory = await _database0.Table<PointsHistoryEntry>().ToListAsync();
            var newHistory = oldHistory.Select(o => new PointsHistory
            {
                Id = o.Id,
                EncryptedContactNumber = o.ContactNumber,
                Action = o.Action,
                PointsChanged = o.PointsChanged,
                NewTotalPoints = o.NewTotalPoints,
                Timestamp = o.Timestamp,
            }).ToList();
            await _database.InsertAllAsync(newHistory);

            // await _database0.DropTableAsync<PointTable>();
            // await _database0.DropTableAsync<PointsHistoryEntry>();
        }
        public static async Task SyncPointsHistoryToSupabaseAsync()
        {
            var unsyncedHistory = await _database.Table<PointsHistory>().Where(h => !h.IsSynced).ToListAsync();
            foreach (var history in unsyncedHistory)
            {
                var success = await SupabaseService.InsertHistoryAsync(history);
                if (success)
                {
                    history.IsSynced = true;
                    await _database.UpdateAsync(history);
                }
            }
        }

        public static async Task<List<PersonInfo>> GetContactsAsync()
        {
            await Init();
            return await _database.Table<PersonInfo>().ToListAsync();
        }

        public static async Task<List<PointTable>> GetContactsAsync0()
        {
            await Init();
            return await _database0.Table<PointTable>().ToListAsync();
        }
        public static async Task<int> SaveContactsBatchAsync(List<PersonInfo> contacts)
        {
            await Init();
            try
            {
                return await _database.InsertAllAsync(contacts);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving batch contacts: {ex.Message}");
                return 0;
            }
        }
        public static async Task<int> SaveContactsBatchAsync0(List<PointTable> contacts)
        {
            await Init();
            try
            {
                return await _database0.InsertAllAsync(contacts);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving batch contacts: {ex.Message}");
                return 0;
            }
        }

        public static async Task<int> UpdateContactAsync(PersonInfo person)
        {
            await Init();
            return await _database.UpdateAsync(person);
        }

        public static async Task<int> UpdateContactAsync0(PointTable contact)
        {
            await Init();
            return await _database0.UpdateAsync(contact);
        }

        // NEW: Insert new history record
        public static async Task<int> InsertHistoryEntryAsync(PointsHistory history)
        {
            await Init();
            return await _database.InsertAsync(history);
        }
        public static async Task<int> InsertHistoryEntryAsync0(PointsHistoryEntry entry)
        {
            await Init();
            return await _database0.InsertAsync(entry);
        }

        // NEW: Get all history (optionally with pagination)
        public static async Task<List<PointsHistory>> GetAllHistoryAsync(int skip = 0, int take = 100)
        {
            await Init();
            return await _database.Table<PointsHistory>()
                                  .OrderByDescending(e => e.Timestamp)
                                  .Skip(skip)
                                  .Take(take)
                                  .ToListAsync();
        }
        public static async Task<List<PointsHistoryEntry>> GetAllHistoryAsync0(int skip = 0, int take = 100)
        {
            await Init();
            return await _database0.Table<PointsHistoryEntry>()
                                  .OrderByDescending(e => e.Timestamp)
                                  .Skip(skip)
                                  .Take(take)
                                  .ToListAsync();
        }

        // NEW: Get single history record by Id
        public static async Task<PointsHistory> GetHistoryEntryAsync(int id)
        {
            await Init();
            return await _database.Table<PointsHistory>()
                                  .Where(e => e.Id == id)
                                  .FirstOrDefaultAsync();
        }
        public static async Task<PointsHistoryEntry> GetHistoryEntryAsync0(int id)
        {
            await Init();
            return await _database0.Table<PointsHistoryEntry>()
                                  .Where(e => e.Id == id)
                                  .FirstOrDefaultAsync();
        }
    }
}
