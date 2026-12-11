using BSE.Tunes.WinUI.Client.Collections;
using BSE.Tunes.WinUI.Client.Contracts.Services;
using BSE.Tunes.WinUI.Client.Models;
using BSE.Tunes.WinUI.Client.Services;
using BSE.Tunes.WinUI.Client.Views;
using BSEtunes.Contracts.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System.Collections.ObjectModel;

namespace BSE.Tunes.WinUI.Client.ViewModels
{
    public partial class AlbumsPageViewModel : RefreshableViewModel
    {
        private readonly IDataService _dataService;
        private readonly IImageService _imageService;
        private readonly INavigationService _navigationService;
        private readonly IResourceService _resourceService;
        private readonly ISelectionStateStore _selectionStateStore;
        private readonly RandomPlaybackService _randomPlaybackService;
        private Genre _selectedGenre { get; set; } = default!;
        
        [ObservableProperty]
        internal partial FuncIncrementalLoadingCollection<CarouselItem> Items { get; set; } = default!;

        [ObservableProperty]
        public partial ObservableCollection<CarouselItem> SelectedItems { get; set; } = new ObservableCollection<CarouselItem>();

        [ObservableProperty]
        public partial ObservableCollection<FlyoutItem> GenreItems { get; set; } = new ObservableCollection<FlyoutItem>();

        [ObservableProperty]
        public partial FlyoutItem SelectedGenreItem { get; set; } = default!;

        public AlbumsPageViewModel(
            IDataService dataService,
            IMessenger messenger,
            IImageService imageService,
            INavigationService navigationService,
            IResourceService resourceService,
            RandomPlaybackService randomPlaybackService,
            ISelectionStateStore selectionStateStore) : base(messenger)
        {
            _dataService = dataService;
            _imageService = imageService;
            _navigationService = navigationService;
            _resourceService = resourceService;
            _selectionStateStore = selectionStateStore;
            _randomPlaybackService = randomPlaybackService;
            
            Initialize();
        }

        protected override async Task LoadDataAsync()
        {
            IsBusy = true;

            _selectedGenre = new Genre
            {
                Name = _resourceService.GetString("AlbumsPage_FilterPanel_AllGenres-Value")
            };

            try
            {
                GenreItems.Clear();

                GenreItems.Add(new FlyoutItem
                {
                    Text = _selectedGenre.Name,
                    Data = _selectedGenre
                });

                var genres = await _dataService.GetAvailableGenresAsync();
                if (genres is { Count: > 0 })
                {
                    int genreCount = genres.Count;
                    
                    for (int i = 0; i < genreCount; i++)
                    {
                        var genre = genres[i];
                        GenreItems.Add(new FlyoutItem
                        {
                            Text = genre.Name ?? string.Empty,
                            Data = genre
                        });
                    }
                }

                SelectedGenreItem = GenreItems.First();
                int? selectedGenreId = await _selectionStateStore.GetSelectedGenreIdAsync();
                if (selectedGenreId.HasValue)
                {
                    SelectedGenreItem = GenreItems.FirstOrDefault(g => g.Data is Genre genre && genre.Id == selectedGenreId.Value) ?? GenreItems.First();
                    if (SelectedGenreItem.Data is Genre selectedGenre && selectedGenre.Id != selectedGenreId.Value)
                    {
                        await _selectionStateStore.SetSelectedGenreIdAsync(selectedGenre.Id);
                    }
                    if (_selectedGenre.Id != selectedGenreId.Value)
                    {
                        _selectedGenre = SelectedGenreItem.Data as Genre ?? _selectedGenre;
                    }
                }

                //await _randomPlaybackService.RefreshAndPrepareInitialAsync(_selectedGenre.Id);
                await LoadAlbumsAsync(_selectedGenre.Id == 0 ? null : _selectedGenre.Name);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LoadAlbumsAsync(string? genreName)
        {
            const int pageSize = 30;

            Items = new FuncIncrementalLoadingCollection<CarouselItem>(
                async (pageIndex, pageSize, cancellationToken) =>
                {
                    var result = await _dataService.GetPagedAlbums(
                        genreName,
                        null,
                        null,
                        null,
                        null,
                        pageIndex + 1,
                        pageSize,
                        AlbumSortOption.Artist);

                    if (result?.Items is not { Count: > 0 } items)
                    {
                        return [];
                    }

                    var carouselItems = new List<CarouselItem>(items.Count);
                    for (int i = 0; i < items.Count; i++)
                    {
                        var album = items[i];
                        if (album != null)
                        {
                            carouselItems.Add(new CarouselItem
                            {
                                Title = album.Title ?? string.Empty,
                                SubTitle = album.Artist?.Name ?? string.Empty,
                                ImagePath = _imageService.GetBitmapSource(album.AlbumId, false),
                                Data = album
                            });
                        }
                    }

                    return carouselItems;
                },
                pageSize);

            await Items.LoadMoreItemsAsync((uint)pageSize);
        }

        [RelayCommand]
        private async Task SelectItemAsync(CarouselItem? item)
        {
            if (item?.Data != null)
            {
                await _navigationService.NavigateToAsync(nameof(AlbumDetailPage), item.Data);
            }
        }

        [RelayCommand]
        private async Task PlayRandomAsync()
        {
            await _randomPlaybackService.PlayAsync();
        }

        [RelayCommand]
        private async Task GenreItemClicked(FlyoutItem? item)
        {
            if (item?.Data is Genre genre)
            {
                IsBusy = true;
                try
                {
                    _selectedGenre = genre;
                    // Store the selected genre 
                    await _selectionStateStore.SetSelectedGenreIdAsync(genre.Id);
                    //await _randomPlaybackService.RefreshAndPrepareInitialAsync(genre.Id);
                    await LoadAlbumsAsync(genre.Id == 0 ? null : genre.Name);
                }
                finally
                {
                    IsBusy = false;
                }
            }
        }
    }
}