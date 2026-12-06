namespace BSE.Tunes.WinUI.Client.Contracts.Services
{
    public interface ISelectionStateStore
    {
        int? SelectedGenreId { get; set; }  

        Task<int?> GetSelectedGenreIdAsync();

        Task SetSelectedGenreIdAsync(int? genreId);
    }
}
