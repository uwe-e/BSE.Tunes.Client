using BSE.Tunes.Shared.Services.Collections;
using BSE.Tunes.Shared.Services.Enums;
using BSE.Tunes.Shared.Services.Models.Contract;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace BSE.Tunes.Shared.Services.Media
{
    public interface IMediaManager
    {
        event Action<PlayerState> PlayerStateChanged;
        event Action<MediaState> MediaStateChanged;
        event Action<Track> InitialTrackPrepared;
        event NotifyCollectionChangedEventHandler PlaylistCollectionChanged;

        NavigableCollection<int> Playlist { get; set; }
        PlayerMode PlayerMode { get; }
        PlayerState PlayerState { get; }
        Track CurrentTrack { get; }
        IReadOnlyList<int> FilteredTrackIds { get; }

        bool CanPlay();
        void Play();

        /// <summary>Refreshes the filtered source without changing the active playback queue.</summary>
        /// <returns>False if a newer genre request superseded this refresh.</returns>
        Task<bool> RefreshFilteredTracksAsync(int? genreId = null);

        /// <summary>Prepares the first filtered track for playback if no queue exists.</summary>
        Task PrepareInitialPlaylistAsync();

        /// <summary>Starts a fresh shuffle of the filtered source.</summary>
        /// <returns>False if the filtered source is empty; playback is then unchanged.</returns>
        Task<bool> PlayRandomAsync();
        Task PlayTracksAsync(PlayerMode playerMode);
        Task PlayTracksAsync(ObservableCollection<int> trackIds, PlayerMode playerMode);

        bool CanPlayPreviousTrack();
        Task PlayPreviousTrackAsync();
        
        bool CanPlayNextTrack();
        Task PlayNextTrackAsync();
        
        void Pause();
        Task InsertTracksToPlayQueueAsync(ObservableCollection<int> trackIds, PlayerMode playerMode);
        void Disconnect();
    }
}
