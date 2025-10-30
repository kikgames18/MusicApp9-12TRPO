using FluentAssertions;
using MusicApp.Models;
using Xunit;

namespace MusicApp.Tests.UnitTests
{
    public class ModelTests
    {
        [Fact]
        [Trait("Category", "Unit")]
        public void Track_DurationFormatted_ShouldFormatCorrectly()
        {
            var track = new Track { Duration = 125 };
            track.DurationFormatted.Should().Be("02:05");
        }

        [Theory]
        [Trait("Category", "Unit")]
        [InlineData(0, "00:00")]
        [InlineData(59, "00:59")]
        [InlineData(60, "01:00")]
        [InlineData(125, "02:05")]
        [InlineData(3599, "59:59")]
        [InlineData(3600, "60:00")]
        public void Track_DurationFormatted_WithVariousSeconds_ShouldFormatCorrectly(int seconds, string expected)
        {
            var track = new Track { Duration = seconds };
            track.DurationFormatted.Should().Be(expected);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void Track_DisplayInfo_ShouldCombineArtistAndTitle()
        {
            var track = new Track
            {
                Artist = "Test Artist",
                Title = "Test Title"
            };

            track.DisplayInfo.Should().Be("Test Artist - Test Title");
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void Track_DefaultValues_ShouldBeEmpty()
        {
            var track = new Track();

            track.FilePath.Should().Be(string.Empty);
            track.Title.Should().Be(string.Empty);
            track.Artist.Should().Be(string.Empty);
            track.Album.Should().Be(string.Empty);
            track.Genre.Should().Be(string.Empty);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void Track_TrackId_ShouldBeSettable()
        {
            var track = new Track { TrackId = 42 };
            track.TrackId.Should().Be(42);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void Track_Year_CanBeNull()
        {
            var track = new Track { Year = null };
            track.Year.Should().BeNull();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void Track_Year_CanHaveValue()
        {
            var track = new Track { Year = 2024 };
            track.Year.Should().Be(2024);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void Playlist_DefaultValues_ShouldBeCorrect()
        {
            var playlist = new Playlist();

            playlist.Name.Should().Be(string.Empty);
            playlist.Description.Should().Be(string.Empty);
            playlist.Tracks.Should().NotBeNull();
            playlist.Tracks.Should().BeEmpty();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void Playlist_PlaylistId_ShouldBeSettable()
        {
            var playlist = new Playlist { PlaylistId = 10 };
            playlist.PlaylistId.Should().Be(10);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void Playlist_Tracks_ShouldBeModifiable()
        {
            var playlist = new Playlist();
            var track = new Track { TrackId = 1, Title = "Test" };

            playlist.Tracks.Add(track);

            playlist.Tracks.Should().HaveCount(1);
            playlist.Tracks.First().Should().Be(track);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void Playlist_Name_ShouldBeSettable()
        {
            var playlist = new Playlist { Name = "My Playlist" };
            playlist.Name.Should().Be("My Playlist");
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void Playlist_Description_ShouldBeSettable()
        {
            var playlist = new Playlist { Description = "Test Description" };
            playlist.Description.Should().Be("Test Description");
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void PlayerState_DefaultValues_ShouldBeCorrect()
        {
            var state = new PlayerState();

            state.StateId.Should().Be(0);
            state.CurrentTrackId.Should().BeNull();
            state.CurrentPlaylistId.Should().BeNull();
            state.PositionSeconds.Should().Be(0);
            state.Volume.Should().Be(0);
            state.IsShuffle.Should().BeFalse();
            state.IsRepeat.Should().BeFalse();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void PlayerState_AllProperties_ShouldBeSettable()
        {
            var state = new PlayerState
            {
                StateId = 1,
                CurrentTrackId = 100,
                CurrentPlaylistId = 5,
                PositionSeconds = 42.5,
                Volume = 0.75,
                IsShuffle = true,
                IsRepeat = true
            };

            state.StateId.Should().Be(1);
            state.CurrentTrackId.Should().Be(100);
            state.CurrentPlaylistId.Should().Be(5);
            state.PositionSeconds.Should().Be(42.5);
            state.Volume.Should().Be(0.75);
            state.IsShuffle.Should().BeTrue();
            state.IsRepeat.Should().BeTrue();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void PlayerState_NullableProperties_CanBeNull()
        {
            var state = new PlayerState
            {
                CurrentTrackId = null,
                CurrentPlaylistId = null
            };

            state.CurrentTrackId.Should().BeNull();
            state.CurrentPlaylistId.Should().BeNull();
        }

        [Theory]
        [Trait("Category", "Unit")]
        [InlineData(0.0)]
        [InlineData(0.5)]
        [InlineData(1.0)]
        public void PlayerState_Volume_ShouldAcceptValidValues(double volume)
        {
            var state = new PlayerState { Volume = volume };
            state.Volume.Should().Be(volume);
        }

        [Theory]
        [Trait("Category", "Unit")]
        [InlineData(0.0)]
        [InlineData(30.5)]
        [InlineData(120.0)]
        [InlineData(3600.0)]
        public void PlayerState_PositionSeconds_ShouldAcceptValidValues(double position)
        {
            var state = new PlayerState { PositionSeconds = position };
            state.PositionSeconds.Should().Be(position);
        }
    }
}
