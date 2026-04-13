using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IntelliJ.Lang.Annotations;
using PointUpdate.Models;
using PointUpdate.Services;

namespace PointUpdate.ViewModels
{
    public partial class UpgradeViewModel : ObservableObject
    {
        [ObservableProperty]
        private bool isBusy;

        [RelayCommand]
        private async Task Upgrade()
        {
            try
            {
                IsBusy = true;

                await ContactDatabase.MigrateDatabase();

                // ✅ If you reached here, migration was successful
                await Application.Current.MainPage.DisplayAlert("Success", "Database upgrade completed successfully.", "OK");
            }
            catch (Exception ex)
            {
                // ❌ An error occurred during migration
                await Application.Current.MainPage.DisplayAlert("Error", $"Migration failed: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
