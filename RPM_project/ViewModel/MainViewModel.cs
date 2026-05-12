using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using GameDatabase.Helper;
using GameDatabase.Model;

namespace GameDatabase.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Game> _allGames;
        private ObservableCollection<Game> _filteredGames;

        private string _searchTitle;
        private string _selectedGenre;
        private int? _minYear;
        private int? _maxYear;

        public ObservableCollection<Game> AllGames
        {
            get => _allGames;
            set { _allGames = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Game> FilteredGames
        {
            get => _filteredGames;
            set { _filteredGames = value; OnPropertyChanged(); }
        }

        public string SearchTitle
        {
            get => _searchTitle;
            set { _searchTitle = value; OnPropertyChanged(); ApplyFilters(); }
        }

        public string SelectedGenre
        {
            get => _selectedGenre;
            set { _selectedGenre = value; OnPropertyChanged(); ApplyFilters(); }
        }

        public int? MinYear
        {
            get => _minYear;
            set { _minYear = value; OnPropertyChanged(); ApplyFilters(); }
        }

        public int? MaxYear
        {
            get => _maxYear;
            set { _maxYear = value; OnPropertyChanged(); ApplyFilters(); }
        }

        public ObservableCollection<string> Genres { get; set; }

        // Commands
        public RelayCommand AddCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand RefreshCommand { get; }

        public MainViewModel()
        {
            var loadedGames = JsonService.LoadGames();
            AllGames = new ObservableCollection<Game>(loadedGames);

            FilteredGames = new ObservableCollection<Game>(AllGames);

            UpdateGenresList();

            AddCommand = new RelayCommand(AddGame);
            DeleteCommand = new RelayCommand(DeleteGame, param => FilteredGames?.Count > 0);
            RefreshCommand = new RelayCommand(_ => ApplyFilters());
        }

        private void UpdateGenresList()
        {
            var genres = AllGames.Select(g => g.Genre).Distinct().OrderBy(g => g).ToList();
            genres.Insert(0, "All");
            Genres = new ObservableCollection<string>(genres);
            OnPropertyChanged(nameof(Genres));
        }

        private void ApplyFilters()
        {
            var query = AllGames.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchTitle))
            {
                query = query.Where(g => g.Title.IndexOf(SearchTitle, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            if (!string.IsNullOrEmpty(SelectedGenre) && SelectedGenre != "All")
            {
                query = query.Where(g => g.Genre == SelectedGenre);
            }

            if (MinYear.HasValue)
            {
                query = query.Where(g => g.ReleaseYear >= MinYear.Value);
            }
            if (MaxYear.HasValue)
            {
                query = query.Where(g => g.ReleaseYear <= MaxYear.Value);
            }

            query = query.OrderBy(g => g.Id);

            FilteredGames = new ObservableCollection<Game>(query.ToList());
        }

        private void AddGame(object parameter)
        {
            var title = Microsoft.VisualBasic.Interaction.InputBox("Enter Game Title:", "Add Game", "");
            if (string.IsNullOrWhiteSpace(title)) return;

            var genre = Microsoft.VisualBasic.Interaction.InputBox("Enter Genre (RPG, Strategy, etc.):", "Add Game", "RPG");
            var yearStr = Microsoft.VisualBasic.Interaction.InputBox("Enter Release Year:", "Add Game", DateTime.Now.Year.ToString());

            if (int.TryParse(yearStr, out int year))
            {
                var newGame = new Game
                {
                    Id = AllGames.Count > 0 ? AllGames.Max(g => g.Id) + 1 : 1,
                    Title = title,
                    Genre = genre,
                    ReleaseYear = year,
                    Rating = 0.0,
                    Developer = "Unknown"
                };

                AllGames.Add(newGame);
                UpdateGenresList();
                ApplyFilters();
                SaveData();
            }
            else
            {
                MessageBox.Show("Invalid Year format.");
            }
        }

        private void DeleteGame(object parameter)
        {
            if (FilteredGames.Count == 0) return;

            var gameToDelete = FilteredGames.FirstOrDefault();
            if (gameToDelete != null)
            {
                if (MessageBox.Show($"Delete {gameToDelete.Title}?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    AllGames.Remove(gameToDelete);
                    UpdateGenresList();
                    ApplyFilters();
                    SaveData();
                }
            }
        }

        private void SaveData()
        {
            JsonService.SaveGames(AllGames.ToList());
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}