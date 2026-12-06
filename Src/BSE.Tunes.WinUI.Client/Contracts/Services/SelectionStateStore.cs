namespace BSE.Tunes.WinUI.Client.Contracts.Services
{
    public class SelectionStateStore(ILocalSettingsService localSettingsService) : ISelectionStateStore
    {
        private readonly ILocalSettingsService _localSettingsService = localSettingsService;

        private const string SelectedGenreIdSettingsKey = "SelectedGenreId";

        public int? SelectedGenreId 
        { 
            get => GetSelectedGenreIdAsync().GetAwaiter().GetResult(); 
            set => SetSelectedGenreIdAsync(value).GetAwaiter().GetResult(); 
        }

        public async Task<int?> GetSelectedGenreIdAsync()
        {
            return await _localSettingsService.ReadSettingAsync<int?>(SelectedGenreIdSettingsKey);
        }

        public async Task SetSelectedGenreIdAsync(int? genreId)
        {
            await _localSettingsService.SaveSettingAsync(SelectedGenreIdSettingsKey, genreId);
        }
    }
}
