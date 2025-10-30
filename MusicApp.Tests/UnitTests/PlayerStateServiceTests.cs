using FluentAssertions;
using MusicApp.Models;
using MusicApp.Services;
using Xunit;

namespace MusicApp.Tests.UnitTests
{
    public class PlayerStateServiceTests
    {
        private readonly PlayerStateService _service;

        public PlayerStateServiceTests()
        {
            _service = new PlayerStateService();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void LoadPlayerState_ShouldReturnPlayerState()
        {
            var state = _service.LoadPlayerState();

            state.Should().NotBeNull();
            state!.StateId.Should().Be(1);
            state.Volume.Should().BeInRange(0.0, 1.0);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void SavePlayerState_ShouldPersistData()
        {
            var originalState = _service.LoadPlayerState();
            originalState.Should().NotBeNull();

            var testState = new PlayerState
            {
                StateId = 1,
                CurrentTrackId = 100,
                CurrentPlaylistId = 5,
                PositionSeconds = 42.5,
                Volume = 0.75,
                IsShuffle = true,
                IsRepeat = true
            };

            _service.SavePlayerState(testState);

            var loadedState = _service.LoadPlayerState();
            loadedState.Should().NotBeNull();
            loadedState!.CurrentTrackId.Should().Be(100);
            loadedState.CurrentPlaylistId.Should().Be(5);
            loadedState.PositionSeconds.Should().Be(42.5);
            loadedState.Volume.Should().Be(0.75);
            loadedState.IsShuffle.Should().BeTrue();
            loadedState.IsRepeat.Should().BeTrue();

            if (originalState != null)
            {
                _service.SavePlayerState(originalState);
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void SavePlayerState_WithNullTrackId_ShouldSaveCorrectly()
        {
            var originalState = _service.LoadPlayerState();

            var testState = new PlayerState
            {
                StateId = 1,
                CurrentTrackId = null,
                CurrentPlaylistId = null,
                PositionSeconds = 0,
                Volume = 0.5,
                IsShuffle = false,
                IsRepeat = false
            };

            _service.SavePlayerState(testState);

            var loadedState = _service.LoadPlayerState();
            loadedState.Should().NotBeNull();
            loadedState!.CurrentTrackId.Should().BeNull();
            loadedState.CurrentPlaylistId.Should().BeNull();

            if (originalState != null)
            {
                _service.SavePlayerState(originalState);
            }
        }

        [Theory]
        [Trait("Category", "Unit")]
        [InlineData(0.0)]
        [InlineData(0.5)]
        [InlineData(1.0)]
        public void SavePlayerState_WithDifferentVolumes_ShouldSaveCorrectly(double volume)
        {
            var originalState = _service.LoadPlayerState();

            var testState = new PlayerState
            {
                StateId = 1,
                Volume = volume,
                PositionSeconds = 0,
                IsShuffle = false,
                IsRepeat = false
            };

            _service.SavePlayerState(testState);

            var loadedState = _service.LoadPlayerState();
            loadedState.Should().NotBeNull();
            loadedState!.Volume.Should().Be(volume);

            if (originalState != null)
            {
                _service.SavePlayerState(originalState);
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void AddToHistory_ShouldNotThrowException()
        {
            var tracks = new MusicLibraryService().GetAllTracks();

            if (tracks.Count > 0)
            {
                var action = () => _service.AddToHistory(tracks.First().TrackId);
                action.Should().NotThrow();
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void AddToHistory_WithInvalidTrackId_ShouldNotThrow()
        {
            var action = () => _service.AddToHistory(-999);
            action.Should().NotThrow();
        }
    }
}
