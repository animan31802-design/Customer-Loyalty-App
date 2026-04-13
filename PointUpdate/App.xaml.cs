using PointUpdate.Services;

namespace PointUpdate
{
    public partial class App : Application
    {
        public static ContactDatabase Database { get; private set; }
        public App()
        {
            InitializeComponent();
            MainPage = new AppShell();

            //string dbPath = Path.Combine(FileSystem.AppDataDirectory, "contacts.db3");
            //Database = new ContactDatabase(dbPath);
        }
    }
}