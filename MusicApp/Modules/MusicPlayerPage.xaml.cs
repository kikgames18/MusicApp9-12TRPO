using Microsoft.Win32;
using MusicApp.Database;
using MusicApp.Models;
using MusicApp.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace MusicApp.Modules
{
    public partial class MusicPlayerPage : Page
    {
        private readonly MainWindow _mainWindow;
        private readonly MusicLibraryService _libraryService = new MusicLibraryService();
        private readonly PlaylistService _playlistService = new PlaylistService();
        private readonly PlayerStateService _stateService = new PlayerStateService();
        private readonly AudioPlayerService _audioPlayer = new AudioPlayerService();

        private List<Track> _currentTracks = new List<Track>();
        private List<Track> _allTracks = new List<Track>();
        private int _currentTrackIndex = -1;
        private bool _isUpdatingSlider = false;
        private DispatcherTimer _timer = new DispatcherTimer();
        private List<int> _shuffledIndices = new List<int>();
        private Random _random = new Random();

        public MusicPlayerPage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;

            if (!DatabaseHelper.TestConnection())
            {
                MessageBox.Show("Не удалось подключиться к базе данных. Проверьте настройки подключения.");
                return;
            }

            DatabaseHelper.InitializeDatabase();

            _timer.Interval = TimeSpan.FromMilliseconds(500);
            _timer.Tick += Timer_Tick;
            _timer.Start();

            _audioPlayer.PlaybackStopped += AudioPlayer_PlaybackStopped;

            LoadPlaylists();
            LoadAllTracks();
            LoadPlayerState();
            UpdatePlaylistContextMenu();
        }

        private void LoadPlaylists()
        {
            var playlists = _playlistService.GetAllPlaylists();
            PlaylistsListBox.ItemsSource = playlists;

            if (playlists.Count > 0)
            {
                PlaylistsListBox.SelectedIndex = 0;
            }
        }

        private void LoadAllTracks()
        {
            _allTracks = _libraryService.GetAllTracks();
            _currentTracks = new List<Track>(_allTracks);
            TracksDataGrid.ItemsSource = _currentTracks;
        }

        private void LoadPlayerState()
        {
            var state = _stateService.LoadPlayerState();
            if (state != null)
            {
                VolumeSlider.Value = state.Volume * 100;
                ShuffleCheckBox.IsChecked = state.IsShuffle;
                RepeatCheckBox.IsChecked = state.IsRepeat;

                if (state.CurrentTrackId.HasValue)
                {
                    var track = _libraryService.GetTrackById(state.CurrentTrackId.Value);
                    if (track != null && File.Exists(track.FilePath))
                    {
                        _currentTrackIndex = _currentTracks.FindIndex(t => t.TrackId == track.TrackId);
                        if (_currentTrackIndex >= 0)
                        {
                            try
                            {
                                _audioPlayer.Load(track.FilePath);
                                _audioPlayer.Volume = (float)state.Volume;
                                _audioPlayer.CurrentTime = TimeSpan.FromSeconds(state.PositionSeconds);
                                UpdateCurrentTrackInfo(track);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Ошибка загрузки последнего трека: {ex.Message}");
                            }
                        }
                    }
                }
            }
        }

        private void SavePlayerState()
        {
            var state = new PlayerState
            {
                StateId = 1,
                CurrentTrackId = _currentTrackIndex >= 0 && _currentTrackIndex < _currentTracks.Count
                    ? _currentTracks[_currentTrackIndex].TrackId
                    : null,
                PositionSeconds = _audioPlayer.CurrentTime.TotalSeconds,
                Volume = _audioPlayer.Volume,
                IsShuffle = ShuffleCheckBox.IsChecked ?? false,
                IsRepeat = RepeatCheckBox.IsChecked ?? false
            };
            _stateService.SavePlayerState(state);
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (_audioPlayer.IsPlaying && !_isUpdatingSlider)
            {
                _isUpdatingSlider = true;
                PositionSlider.Maximum = _audioPlayer.TotalTime.TotalSeconds;
                PositionSlider.Value = _audioPlayer.CurrentTime.TotalSeconds;
                CurrentTimeText.Text = _audioPlayer.CurrentTime.ToString(@"mm\:ss");
                TotalTimeText.Text = _audioPlayer.TotalTime.ToString(@"mm\:ss");
                _isUpdatingSlider = false;
            }
        }

        private void AudioPlayer_PlaybackStopped(object? sender, EventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                PlayPauseButton.Content = "▶";

                if (RepeatCheckBox.IsChecked == true)
                {
                    PlayCurrentTrack();
                }
                else
                {
                    PlayNext();
                }
            });
        }

        private void AddFiles_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Аудио файлы|*.mp3;*.wav;*.flac;*.m4a;*.wma;*.aac|Все файлы|*.*",
                Multiselect = true
            };

            if (openFileDialog.ShowDialog() == true)
            {
                foreach (var file in openFileDialog.FileNames)
                {
                    _libraryService.AddTrack(file);
                }
                LoadAllTracks();
                UpdateCurrentPlaylist();
            }
        }

        private void AddFolder_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog();

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var audioExtensions = new[] { ".mp3", ".wav", ".flac", ".m4a", ".wma", ".aac" };
                var files = Directory.GetFiles(dialog.SelectedPath, "*.*", SearchOption.AllDirectories)
                    .Where(f => audioExtensions.Contains(Path.GetExtension(f).ToLower()));

                int addedCount = 0;
                foreach (var file in files)
                {
                    try
                    {
                        _libraryService.AddTrack(file);
                        addedCount++;
                    }
                    catch { }
                }

                MessageBox.Show($"Добавлено треков: {addedCount}");
                LoadAllTracks();
                UpdateCurrentPlaylist();
            }
        }

        private void CreatePlaylist_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new TextInputDialog("Создание плейлиста", "Введите название плейлиста:");
            if (dialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.ResponseText))
            {
                _playlistService.CreatePlaylist(dialog.ResponseText);
                LoadPlaylists();
            }
        }

        private void PlaylistsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateCurrentPlaylist();
        }

        private void UpdateCurrentPlaylist()
        {
            if (PlaylistsListBox.SelectedItem is Playlist playlist)
            {
                if (playlist.Name == "Все треки")
                {
                    _currentTracks = new List<Track>(_allTracks);
                }
                else
                {
                    _currentTracks = _playlistService.GetPlaylistTracks(playlist.PlaylistId);
                }
                TracksDataGrid.ItemsSource = _currentTracks;
                GenerateShuffleOrder();
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                UpdateCurrentPlaylist();
            }
            else
            {
                _currentTracks = _libraryService.SearchTracks(SearchBox.Text);
                TracksDataGrid.ItemsSource = _currentTracks;
            }
        }

        private void ClearSearch_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Clear();
        }

        private void TracksDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (TracksDataGrid.SelectedItem is Track track)
            {
                _currentTrackIndex = _currentTracks.IndexOf(track);
                PlayCurrentTrack();
            }
        }

        private void PlayCurrentTrack()
        {
            if (_currentTrackIndex < 0 || _currentTrackIndex >= _currentTracks.Count)
                return;

            var track = _currentTracks[_currentTrackIndex];

            if (!File.Exists(track.FilePath))
            {
                MessageBox.Show("Файл не найден: " + track.FilePath);
                return;
            }

            try
            {
                _audioPlayer.Load(track.FilePath);
                _audioPlayer.Volume = (float)(VolumeSlider.Value / 100.0);
                _audioPlayer.Play();
                PlayPauseButton.Content = "⏸";
                UpdateCurrentTrackInfo(track);
                _stateService.AddToHistory(track.TrackId);
                SavePlayerState();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка воспроизведения: {ex.Message}");
            }
        }

        private void UpdateCurrentTrackInfo(Track track)
        {
            CurrentTrackTitle.Text = track.Title;
            CurrentTrackArtist.Text = track.Artist;
        }

        private void PlayPauseButton_Click(object sender, RoutedEventArgs e)
        {
            if (_audioPlayer.IsPlaying)
            {
                _audioPlayer.Pause();
                PlayPauseButton.Content = "▶";
                SavePlayerState();
            }
            else if (_audioPlayer.IsPaused)
            {
                _audioPlayer.Play();
                PlayPauseButton.Content = "⏸";
            }
            else
            {
                if (_currentTracks.Count > 0)
                {
                    if (_currentTrackIndex < 0)
                        _currentTrackIndex = 0;
                    PlayCurrentTrack();
                }
            }
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            _audioPlayer.Stop();
            PlayPauseButton.Content = "▶";
            PositionSlider.Value = 0;
            CurrentTimeText.Text = "00:00";
            SavePlayerState();
        }

        private void PreviousButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentTracks.Count == 0) return;

            if (ShuffleCheckBox.IsChecked == true)
            {
                int currentShufflePos = _shuffledIndices.IndexOf(_currentTrackIndex);
                if (currentShufflePos > 0)
                {
                    _currentTrackIndex = _shuffledIndices[currentShufflePos - 1];
                }
                else
                {
                    _currentTrackIndex = _shuffledIndices[_shuffledIndices.Count - 1];
                }
            }
            else
            {
                _currentTrackIndex--;
                if (_currentTrackIndex < 0)
                    _currentTrackIndex = _currentTracks.Count - 1;
            }

            PlayCurrentTrack();
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            PlayNext();
        }

        private void PlayNext()
        {
            if (_currentTracks.Count == 0) return;

            if (ShuffleCheckBox.IsChecked == true)
            {
                int currentShufflePos = _shuffledIndices.IndexOf(_currentTrackIndex);
                if (currentShufflePos < _shuffledIndices.Count - 1)
                {
                    _currentTrackIndex = _shuffledIndices[currentShufflePos + 1];
                }
                else
                {
                    _currentTrackIndex = _shuffledIndices[0];
                }
            }
            else
            {
                _currentTrackIndex++;
                if (_currentTrackIndex >= _currentTracks.Count)
                    _currentTrackIndex = 0;
            }

            PlayCurrentTrack();
        }

        private void PositionSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!_isUpdatingSlider && _audioPlayer.TotalTime.TotalSeconds > 0)
            {
                _audioPlayer.CurrentTime = TimeSpan.FromSeconds(PositionSlider.Value);
            }
        }

        private void VolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            _audioPlayer.Volume = (float)(VolumeSlider.Value / 100.0);
            SavePlayerState();
        }

        private void ShuffleCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            GenerateShuffleOrder();
            SavePlayerState();
        }

        private void RepeatCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            SavePlayerState();
        }

        private void GenerateShuffleOrder()
        {
            _shuffledIndices = Enumerable.Range(0, _currentTracks.Count).ToList();

            for (int i = _shuffledIndices.Count - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                var temp = _shuffledIndices[i];
                _shuffledIndices[i] = _shuffledIndices[j];
                _shuffledIndices[j] = temp;
            }
        }

        private void DeleteTrack_Click(object sender, RoutedEventArgs e)
        {
            if (TracksDataGrid.SelectedItem is Track track)
            {
                var result = MessageBox.Show(
                    $"Удалить трек '{track.Title}' из библиотеки?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _libraryService.DeleteTrack(track.TrackId);
                    LoadAllTracks();
                    UpdateCurrentPlaylist();
                }
            }
        }

        private void UpdatePlaylistContextMenu()
        {
            AddToPlaylistMenuItem.Items.Clear();
            var playlists = _playlistService.GetAllPlaylists().Where(p => p.Name != "Все треки");

            foreach (var playlist in playlists)
            {
                var menuItem = new MenuItem { Header = playlist.Name, Tag = playlist };
                menuItem.Click += (s, e) =>
                {
                    if (TracksDataGrid.SelectedItem is Track track && s is MenuItem mi && mi.Tag is Playlist pl)
                    {
                        _playlistService.AddTrackToPlaylist(pl.PlaylistId, track.TrackId);
                        MessageBox.Show($"Трек добавлен в плейлист '{pl.Name}'");
                    }
                };
                AddToPlaylistMenuItem.Items.Add(menuItem);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            SavePlayerState();
            _audioPlayer.Stop();
            _timer.Stop();
            _mainWindow.ShowModuleSelection();
        }
    }

    public class TextInputDialog : Window
    {
        private readonly TextBox _textBox;
        public string ResponseText => _textBox.Text;

        public TextInputDialog(string title, string question)
        {
            Title = title;
            Width = 400;
            Height = 150;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;

            var grid = new Grid { Margin = new Thickness(10) };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var label = new TextBlock { Text = question, Margin = new Thickness(0, 0, 0, 10) };
            Grid.SetRow(label, 0);

            _textBox = new TextBox { Margin = new Thickness(0, 0, 0, 10) };
            Grid.SetRow(_textBox, 1);

            var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            var okButton = new Button { Content = "OK", Width = 80, Margin = new Thickness(0, 0, 10, 0), IsDefault = true };
            okButton.Click += (s, e) => { DialogResult = true; Close(); };
            var cancelButton = new Button { Content = "Отмена", Width = 80, IsCancel = true };
            buttonPanel.Children.Add(okButton);
            buttonPanel.Children.Add(cancelButton);
            Grid.SetRow(buttonPanel, 2);

            grid.Children.Add(label);
            grid.Children.Add(_textBox);
            grid.Children.Add(buttonPanel);

            Content = grid;
        }
    }
}
