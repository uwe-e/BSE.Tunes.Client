using BSE.Tunes.WinUI.Client.Contracts.Services;
using BSE.Tunes.WinUI.Client.Messages;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;

namespace BSE.Tunes.WinUI.Client.ViewModels
{
    public partial class RandomPlayerViewModel : RefreshableViewModel
    {
        private readonly IDataService _dataService;
        private readonly IMediaManager _mediaManager;
        private readonly ISelectionStateStore _selectionStateStore;
        private readonly IResourceService _resourceService;

        [ObservableProperty]
        public partial string Text { get; set; } = string.Empty;

        public RandomPlayerViewModel(
            IDataService dataService,
            IMediaManager mediaManager,
            IMessenger messenger,
            ISelectionStateStore selectionStateStore,
            IResourceService resourceService) : base(messenger)
        {
            _dataService = dataService;
            _mediaManager = mediaManager;
            _selectionStateStore = selectionStateStore;
            _resourceService = resourceService;

            Initialize();

        }

        protected override async Task LoadDataAsync()
        {
            IsBusy = true;

            int? selectedGenreId = await _selectionStateStore.GetSelectedGenreIdAsync();

            Track? track = await _mediaManager.LoadRandomPlaylistAsync(selectedGenreId == 0 ? null : selectedGenreId);
            if (track != null)
            {
                Messenger.Send(new TrackChangedMessage(track));
            }

            await LoadSystemInfo();

            ButtonPlayRandomCommand?.NotifyCanExecuteChanged();

            IsBusy = false;

        }

        private async Task LoadSystemInfo()
        {
            int countTracks = await _dataService.GetAvailableTrackCount();
            Text = string.Format(
                _resourceService.GetString("MainPage_RandomPlayer_Button_Text"), countTracks);
        }

        private bool CanPlayRandom()
        {
            return _mediaManager.CanPlay();
        }

        [RelayCommand(CanExecute = nameof(CanPlayRandom))]
        private async Task ButtonPlayRandomAsync()
        {
            int? selectedGenreId = await _selectionStateStore.GetSelectedGenreIdAsync();
            if (await _mediaManager.LoadRandomPlaylistAsync(selectedGenreId == 0 ? null : selectedGenreId) is not null)
            {
                await _mediaManager.PlayRandomAsync();
            }
        }
    }
}
