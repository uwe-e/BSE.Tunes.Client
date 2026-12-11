using BSE.Tunes.WinUI.Client.Contracts.Services;

namespace BSE.Tunes.WinUI.Client.Services;

public class RandomPlaybackService(
    IMediaManager mediaManager,
    ISelectionStateStore selectionStateStore,
    IDialogService dialogService,
    IResourceService resourceService)
{
    public async Task<bool> RefreshAsync(int? genreId)
    {
        try
        {
            return await mediaManager.RefreshFilteredTracksAsync(genreId is 0 ? null : genreId);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            await dialogService.ShowAlertAsync(
                resourceService.GetString("RandomPlayback_Error_Title"),
                resourceService.GetString("RandomPlayback_LoadError"));
            return false;
        }
    }

    public async Task InitializeAsync()
    {
        if (mediaManager.CanPlay())
        {
            return;
        }

        int? genreId = await selectionStateStore.GetSelectedGenreIdAsync();
        if (!await RefreshAsync(genreId))
        {
            return;
        }

        try
        {
            await mediaManager.PrepareInitialPlaylistAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            await dialogService.ShowAlertAsync(
                resourceService.GetString("RandomPlayback_Error_Title"),
                resourceService.GetString("RandomPlayback_LoadError"));
        }
    }

    public async Task PlayAsync()
    {
        int? genreId = await selectionStateStore.GetSelectedGenreIdAsync();
        if (!await RefreshAsync(genreId))
        {
            return;
        }

        if (!await mediaManager.PlayRandomAsync())
        {
            await dialogService.ShowAlertAsync(
                resourceService.GetString("RandomPlayback_Empty_Title"),
                resourceService.GetString("RandomPlayback_Empty"));
        }
    }
}
