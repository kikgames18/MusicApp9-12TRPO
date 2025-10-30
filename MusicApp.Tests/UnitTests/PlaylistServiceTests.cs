using FluentAssertions;
using MusicApp.Models;
using MusicApp.Services;
using Xunit;

namespace MusicApp.Tests.UnitTests
{
    public class PlaylistServiceTests : IDisposable
    {
        private readonly PlaylistService _playlistService;
        private readonly MusicLibraryService _libraryService;
        private readonly List<int> _createdPlaylistIds = new List<int>();

        public PlaylistServiceTests()
        {
            _playlistService = new PlaylistService();
            _libraryService = new MusicLibraryService();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetAllPlaylists_ShouldReturnList()
        {
            var playlists = _playlistService.GetAllPlaylists();

            playlists.Should().NotBeNull();
            playlists.Should().BeOfType<List<Playlist>>();
            playlists.Should().Contain(p => p.Name == "Все треки");
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void CreatePlaylist_WithValidName_ShouldCreatePlaylist()
        {
            var playlistName = $"Test Playlist {Guid.NewGuid()}";
            var playlist = _playlistService.CreatePlaylist(playlistName, "Test Description");

            try
            {
                playlist.Should().NotBeNull();
                playlist!.Name.Should().Be(playlistName);
                playlist.Description.Should().Be("Test Description");
                playlist.PlaylistId.Should().BeGreaterThan(0);
                _createdPlaylistIds.Add(playlist.PlaylistId);
            }
            finally
            {
                if (playlist != null)
                {
                    _playlistService.DeletePlaylist(playlist.PlaylistId);
                }
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void CreatePlaylist_WithEmptyDescription_ShouldCreatePlaylist()
        {
            var playlistName = $"Test Playlist {Guid.NewGuid()}";
            var playlist = _playlistService.CreatePlaylist(playlistName);

            try
            {
                playlist.Should().NotBeNull();
                playlist!.Name.Should().Be(playlistName);
                playlist.Description.Should().Be("");
                _createdPlaylistIds.Add(playlist.PlaylistId);
            }
            finally
            {
                if (playlist != null)
                {
                    _playlistService.DeletePlaylist(playlist.PlaylistId);
                }
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetPlaylistById_WithValidId_ShouldReturnPlaylist()
        {
            var playlists = _playlistService.GetAllPlaylists();

            if (playlists.Count > 0)
            {
                var existingPlaylist = playlists.First();
                var playlist = _playlistService.GetPlaylistById(existingPlaylist.PlaylistId);

                playlist.Should().NotBeNull();
                playlist!.PlaylistId.Should().Be(existingPlaylist.PlaylistId);
                playlist.Name.Should().Be(existingPlaylist.Name);
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetPlaylistById_WithInvalidId_ShouldReturnNull()
        {
            var playlist = _playlistService.GetPlaylistById(-999);

            playlist.Should().BeNull();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void DeletePlaylist_WithValidId_ShouldDeletePlaylist()
        {
            var playlistName = $"Test Playlist {Guid.NewGuid()}";
            var playlist = _playlistService.CreatePlaylist(playlistName);

            playlist.Should().NotBeNull();
            var playlistId = playlist!.PlaylistId;

            _playlistService.DeletePlaylist(playlistId);

            var deletedPlaylist = _playlistService.GetPlaylistById(playlistId);
            deletedPlaylist.Should().BeNull();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetPlaylistTracks_WithEmptyPlaylist_ShouldReturnEmptyList()
        {
            var playlistName = $"Test Playlist {Guid.NewGuid()}";
            var playlist = _playlistService.CreatePlaylist(playlistName);

            try
            {
                playlist.Should().NotBeNull();
                _createdPlaylistIds.Add(playlist!.PlaylistId);

                var tracks = _playlistService.GetPlaylistTracks(playlist.PlaylistId);

                tracks.Should().NotBeNull();
                tracks.Should().BeEmpty();
            }
            finally
            {
                if (playlist != null)
                {
                    _playlistService.DeletePlaylist(playlist.PlaylistId);
                }
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void AddTrackToPlaylist_WithValidIds_ShouldAddTrack()
        {
            var playlistName = $"Test Playlist {Guid.NewGuid()}";
            var playlist = _playlistService.CreatePlaylist(playlistName);

            try
            {
                playlist.Should().NotBeNull();
                _createdPlaylistIds.Add(playlist!.PlaylistId);

                var allTracks = _libraryService.GetAllTracks();
                if (allTracks.Count > 0)
                {
                    var track = allTracks.First();
                    _playlistService.AddTrackToPlaylist(playlist.PlaylistId, track.TrackId);

                    var playlistTracks = _playlistService.GetPlaylistTracks(playlist.PlaylistId);
                    playlistTracks.Should().Contain(t => t.TrackId == track.TrackId);
                }
            }
            finally
            {
                if (playlist != null)
                {
                    _playlistService.DeletePlaylist(playlist.PlaylistId);
                }
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void AddTrackToPlaylist_DuplicateTrack_ShouldNotAddTwice()
        {
            var playlistName = $"Test Playlist {Guid.NewGuid()}";
            var playlist = _playlistService.CreatePlaylist(playlistName);

            try
            {
                playlist.Should().NotBeNull();
                _createdPlaylistIds.Add(playlist!.PlaylistId);

                var allTracks = _libraryService.GetAllTracks();
                if (allTracks.Count > 0)
                {
                    var track = allTracks.First();

                    _playlistService.AddTrackToPlaylist(playlist.PlaylistId, track.TrackId);
                    _playlistService.AddTrackToPlaylist(playlist.PlaylistId, track.TrackId);

                    var playlistTracks = _playlistService.GetPlaylistTracks(playlist.PlaylistId);
                    playlistTracks.Count(t => t.TrackId == track.TrackId).Should().Be(1);
                }
            }
            finally
            {
                if (playlist != null)
                {
                    _playlistService.DeletePlaylist(playlist.PlaylistId);
                }
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void RemoveTrackFromPlaylist_WithValidIds_ShouldRemoveTrack()
        {
            var playlistName = $"Test Playlist {Guid.NewGuid()}";
            var playlist = _playlistService.CreatePlaylist(playlistName);

            try
            {
                playlist.Should().NotBeNull();
                _createdPlaylistIds.Add(playlist!.PlaylistId);

                var allTracks = _libraryService.GetAllTracks();
                if (allTracks.Count > 0)
                {
                    var track = allTracks.First();

                    _playlistService.AddTrackToPlaylist(playlist.PlaylistId, track.TrackId);
                    var tracksAfterAdd = _playlistService.GetPlaylistTracks(playlist.PlaylistId);
                    tracksAfterAdd.Should().Contain(t => t.TrackId == track.TrackId);

                    _playlistService.RemoveTrackFromPlaylist(playlist.PlaylistId, track.TrackId);
                    var tracksAfterRemove = _playlistService.GetPlaylistTracks(playlist.PlaylistId);
                    tracksAfterRemove.Should().NotContain(t => t.TrackId == track.TrackId);
                }
            }
            finally
            {
                if (playlist != null)
                {
                    _playlistService.DeletePlaylist(playlist.PlaylistId);
                }
            }
        }

        public void Dispose()
        {
            foreach (var playlistId in _createdPlaylistIds)
            {
                try
                {
                    _playlistService.DeletePlaylist(playlistId);
                }
                catch { }
            }
        }
    }
}
