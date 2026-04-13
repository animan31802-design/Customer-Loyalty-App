using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IntelliJ.Lang.Annotations;
using PointUpdate.Models;
using PointUpdate.Services;

namespace PointUpdate.ViewModels
{
    public partial class HistoryViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<PointsHistoryGroup> groupedHistoryEntries = new();

        [ObservableProperty]
        private string totalPointsSummary;

        [ObservableProperty]
        private string currentRangeText;

        [ObservableProperty]
        private bool isEmpty;

        [ObservableProperty]
        private bool isBusy;

        //public ICommand RefreshCommand => new AsyncRelayCommand(async () => await LoadByRangeAsync());
        public IRelayCommand RefreshCommand { get; }

        public DateTime currentStartDate = DateTime.Today;
        public string currentRangeType = "Day";

        public HistoryViewModel()
        {
            RefreshCommand = new RelayCommand(async () => await LoadHistoryAsync());
            LoadHistoryAsync();
        }
        private async Task LoadHistoryAsync()
        {
            var allEntries = await ContactDatabase.GetAllHistoryAsync();

            var grouped = allEntries
                .GroupBy(e => e.Timestamp.ToString("yyyy-MM-dd")) // group by date
                .Select(g => new PointsHistoryGroup(g.Key, g))
                .ToList();

            GroupedHistoryEntries.Clear();
            foreach (var group in grouped)
                GroupedHistoryEntries.Add(group);

            IsEmpty = !GroupedHistoryEntries.Any();

            int totalPoints = allEntries.Sum(e => e.PointsChanged);
            TotalPointsSummary = $"{totalPoints}";
        }

        public async Task LoadByRangeAsync()
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;
                var allHistory = await ContactDatabase.GetAllHistoryAsync();

                DateTime start, end;

                switch (currentRangeType)
                {
                    case "Day":
                        start = currentStartDate.Date;
                        end = start.AddDays(1);
                        CurrentRangeText = start.ToString("MMMM dd, yyyy");
                        break;
                    case "Week":
                        {
                            int diff = (7 + (currentStartDate.DayOfWeek - DayOfWeek.Monday)) % 7;
                            start = currentStartDate.AddDays(-1 * diff).Date;
                            end = start.AddDays(6); // 6 days later makes a full week (Monday to Sunday)
                                                    // Format: e.g., "Apr 29, 2025 - May 05, 2025"
                            if (start.Year == end.Year)
                            {
                                CurrentRangeText = $"{start:MMM dd} - {end:MMM dd, yyyy}";
                            }
                            else
                            {
                                CurrentRangeText = $"{start:MMM dd, yyyy} - {end:MMM dd, yyyy}";
                            }
                            break;
                        }

                    case "Month":
                        start = new DateTime(currentStartDate.Year, currentStartDate.Month, 1);
                        end = start.AddMonths(1);
                        CurrentRangeText = start.ToString("MMMM yyyy");
                        break;
                    case "Year":
                        start = new DateTime(currentStartDate.Year, 1, 1);
                        end = start.AddYears(1);
                        CurrentRangeText = start.ToString("yyyy");
                        break;
                    default:
                        start = DateTime.MinValue;
                        end = DateTime.MaxValue;
                        break;
                }

                var filtered = allHistory.Where(e => e.Timestamp >= start && e.Timestamp < end)
                                         .OrderBy(e => e.Timestamp)
                                         .ToList();

                // Group by date
                var grouped = filtered
                    .GroupBy(e => e.Timestamp.ToString("yyyy-MM-dd"))
                    .Select(g => new PointsHistoryGroup(g.Key, g));

                GroupedHistoryEntries.Clear();
                foreach (var group in grouped)
                {
                    GroupedHistoryEntries.Add(group);
                }

                TotalPointsSummary = $"{filtered.Sum(x => x.PointsChanged)}";
                IsEmpty = !filtered.Any();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading range: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }

}