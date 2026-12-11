using BSE.Tunes.Maui.Client.Services;
using BSE.Tunes.Shared.Services.Media;

namespace BSE.Tunes.Maui.Client.ViewModels
{
    public class RandomPlayerButtonViewModel : ViewModelBase
    {
        private readonly IMediaManager _mediaManager;
        private readonly IResourceService _resourceService;
        private readonly IDataService _dataService;
        private readonly IPageDialogService _pageDialogService;
        private DelegateCommand _playRandomCommand;
        private string _text;

        public DelegateCommand PlayRandomCommand => _playRandomCommand ??= new DelegateCommand(async () => await PlayRandomAsync());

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
            IMediaManager mediaManager,
            IResourceService resourceService,
            IDataService dataService,
            IPageDialogService pageDialogService) : base(navigationService)
        {
            _mediaManager = mediaManager;
            _resourceService = resourceService;
            _dataService = dataService;
            _pageDialogService = pageDialogService;

            LoadData();
        }

        private void LoadData()
        {
            _ = LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            if (!_mediaManager.CanPlay() && await RefreshFilteredTracksAsync())
            {
                try
                {
                    await _mediaManager.PrepareInitialPlaylistAsync();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex);
                    await _pageDialogService.DisplayAlertAsync(
                        _resourceService.GetString("RandomPlayback_Error_Title"),
                        _resourceService.GetString("RandomPlayback_LoadError"),
                        _resourceService.GetString("Dialog_Result_Ok"));
                }
            }
            await LoadSystemInfo();

            IsBusy = false;
        }

        private async Task LoadSystemInfo()
        {
            int countTracks = await _dataService.GetAvailableTrackCount();
            Text = string.Format(
                _resourceService.GetString("HomePage_RandomPlayerButton_Button_Text"), countTracks);
        }

        private async Task<bool> RefreshFilteredTracksAsync()
        {
            try
            {
                return await _mediaManager.RefreshFilteredTracksAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                await _pageDialogService.DisplayAlertAsync(
                    _resourceService.GetString("RandomPlayback_Error_Title"),
                    _resourceService.GetString("RandomPlayback_LoadError"),
                    _resourceService.GetString("Dialog_Result_Ok"));
                return false;
            }
        }

        private async Task PlayRandomAsync()
        {
            if (await RefreshFilteredTracksAsync() && !await _mediaManager.PlayRandomAsync())
            {
                await _pageDialogService.DisplayAlertAsync(
                    _resourceService.GetString("RandomPlayback_Empty_Title"),
                    _resourceService.GetString("RandomPlayback_Empty"),
                    _resourceService.GetString("Dialog_Result_Ok"));
            }
        }
    }
}
