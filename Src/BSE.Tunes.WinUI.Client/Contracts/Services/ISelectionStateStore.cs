namespace BSE.Tunes.WinUI.Client.Contracts.Services
{
    public interface ISelectionStateStore
    {
        Task<int?> GetSelectedGenreIdAsync();

        Task SetSelectedGenreIdAsync(int? genreId);
    }
}
