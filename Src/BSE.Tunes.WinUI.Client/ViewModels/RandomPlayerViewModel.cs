using BSE.Tunes.WinUI.Client.Contracts.Services;
using BSE.Tunes.WinUI.Client.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;

namespace BSE.Tunes.WinUI.Client.ViewModels
{
    public partial class RandomPlayerViewModel : RefreshableViewModel
    {
        private readonly IDataService _dataService;
        private readonly RandomPlaybackService _randomPlaybackService;
        private readonly IResourceService _resourceService;

        [ObservableProperty]
        public partial string Text { get; set; } = string.Empty;

        public RandomPlayerViewModel(
            IDataService dataService,
            RandomPlaybackService randomPlaybackService,
            IMessenger messenger,
            IResourceService resourceService) : base(messenger)
        {
            _dataService = dataService;
            _randomPlaybackService = randomPlaybackService;
            _resourceService = resourceService;

            Initialize();

        }

        protected override async Task LoadDataAsync()
        {
            IsBusy = true;

            await _randomPlaybackService.InitializeAsync();
            await LoadSystemInfo();

            IsBusy = false;

        }

        private async Task LoadSystemInfo()
        {
            int countTracks = await _dataService.GetAvailableTrackCount();
            Text = string.Format(
                _resourceService.GetString("MainPage_RandomPlayer_Button_Text"), countTracks);
        }

        [RelayCommand]
        private async Task ButtonPlayRandomAsync()
        {
            await _randomPlaybackService.PlayAsync();
        }
    }
}
