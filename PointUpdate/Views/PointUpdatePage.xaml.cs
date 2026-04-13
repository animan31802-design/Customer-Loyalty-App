using AndroidX.Core.App;
using AndroidX.Core.Content;
using Android;
using Android.Content.PM;
using Android.App;
using PointUpdate.Models;
using PointUpdate.Services;
using PointUpdate.ViewModels;

namespace PointUpdate.Views;

public partial class PointUpdatePage : ContentPage
{
    private PointUpdateViewModel viewModel;
    public PointUpdatePage()
	{
		InitializeComponent();
        viewModel = new PointUpdateViewModel();
        BindingContext = viewModel;
        Loaded += OnLoaded;
    }
    private async void OnLoaded(object sender, EventArgs e)
    {
        await viewModel.InitializeAsync();
    }
}