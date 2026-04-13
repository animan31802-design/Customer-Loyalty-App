using PointUpdate.ViewModels; // Make sure this matches your actual namespace

namespace PointUpdate.Views
{
    public partial class HistoryPage : ContentPage
    {
        private HistoryViewModel VM => BindingContext as HistoryViewModel;

        public HistoryPage()
        {
            InitializeComponent();
            BindingContext = new HistoryViewModel();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            RangePicker.SelectedIndex = 0; // Default to "Day"
            await VM.LoadByRangeAsync();
            CurrentRangeLabel.Text = VM.CurrentRangeText;
        }

        private async void OnRangeChanged(object sender, EventArgs e)
        {
            VM.currentRangeType = RangePicker.SelectedItem?.ToString() ?? "Day";
            VM.currentStartDate = DateTime.Today; // Reset to today when range type changes
            await VM.LoadByRangeAsync();
            CurrentRangeLabel.Text = VM.CurrentRangeText;
        }

        private async void OnPreviousClicked(object sender, EventArgs e)
        {
            switch (VM.currentRangeType)
            {
                case "Day":
                    VM.currentStartDate = VM.currentStartDate.AddDays(-1);
                    break;
                case "Week":
                    VM.currentStartDate = VM.currentStartDate.AddDays(-7);
                    break;
                case "Month":
                    VM.currentStartDate = VM.currentStartDate.AddMonths(-1);
                    break;
                case "Year":
                    VM.currentStartDate = VM.currentStartDate.AddYears(-1);
                    break;
            }
            await VM.LoadByRangeAsync();
            CurrentRangeLabel.Text = VM.CurrentRangeText;
        }

        private async void OnNextClicked(object sender, EventArgs e)
        {
            switch (VM.currentRangeType)
            {
                case "Day":
                    VM.currentStartDate = VM.currentStartDate.AddDays(1);
                    break;
                case "Week":
                    VM.currentStartDate = VM.currentStartDate.AddDays(7);
                    break;
                case "Month":
                    VM.currentStartDate = VM.currentStartDate.AddMonths(1);
                    break;
                case "Year":
                    VM.currentStartDate = VM.currentStartDate.AddYears(1);
                    break;
            }
            await VM.LoadByRangeAsync();
            CurrentRangeLabel.Text = VM.CurrentRangeText;
        }
    }

}
