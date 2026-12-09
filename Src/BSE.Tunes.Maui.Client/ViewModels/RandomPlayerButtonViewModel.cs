using BSE.Tunes.Maui.Client.Events;
using BSE.Tunes.Maui.Client.Services;
using BSE.Tunes.Shared.Services.Media;

namespace BSE.Tunes.Maui.Client.ViewModels
{
    public class RandomPlayerButtonViewModel : ViewModelBase
    {
        private readonly IEventAggregator _eventAggregator;
        private readonly IMediaManager _mediaManager;
        private readonly IResourceService _resourceService;
        private readonly IDataService _dataService;
        private DelegateCommand _playRandomCommand;
        private string _text;

        public DelegateCommand PlayRandomCommand => _playRandomCommand ??= new DelegateCommand(async() => await PlayRandomAsync(), CanPlayRandom);

        public string Text
        {
            get
            {
                return _text;
            }
            set
            {
                SetProperty<string>(ref _text, value);
            }
        }

        public RandomPlayerButtonViewModel(INavigationService navigationService,
            IEventAggregator eventAggregator,
            IMediaManager mediaManager,
            IResourceService resourceService,
            IDataService dataService) : base(navigationService)
        {
            _eventAggregator = eventAggregator;
            _mediaManager = mediaManager;
            _resourceService = resourceService;
            _dataService = dataService;

            LoadData();
        }

        private void LoadData()
        {
            _ = LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            Track track = await _mediaManager.LoadRandomPlaylistAsync();
            if (track != null)
            {
                _eventAggregator.GetEvent<TrackChangedEvent>().Publish(track);
            }

            PlayRandomCommand.RaiseCanExecuteChanged();
            await LoadSystemInfo();

            IsBusy = false;
        }

        private async Task LoadSystemInfo()
        {
            int countTracks = await _dataService.GetAvailableTrackCount();
            Text = string.Format(
                _resourceService.GetString("HomePage_RandomPlayerButton_Button_Text"), countTracks);
        }

        private bool CanPlayRandom()
        {
            return _mediaManager.CanPlay();
        }

        private async Task PlayRandomAsync()
        {
            if (await _mediaManager.LoadRandomPlaylistAsync() is not null)
            {
                await _mediaManager.PlayRandomAsync();
            }
        }
    }
}
