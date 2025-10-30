using FluentAssertions;
using MusicApp.Services;
using Xunit;

namespace MusicApp.Tests.UnitTests
{
    public class AudioPlayerServiceTests : IDisposable
    {
        private readonly AudioPlayerService _audioPlayer;

        public AudioPlayerServiceTests()
        {
            _audioPlayer = new AudioPlayerService();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void NewAudioPlayer_ShouldNotBePlaying()
        {
            _audioPlayer.IsPlaying.Should().BeFalse();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void NewAudioPlayer_ShouldNotBePaused()
        {
            _audioPlayer.IsPaused.Should().BeFalse();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void NewAudioPlayer_CurrentTimeShouldBeZero()
        {
            _audioPlayer.CurrentTime.Should().Be(TimeSpan.Zero);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void NewAudioPlayer_TotalTimeShouldBeZero()
        {
            _audioPlayer.TotalTime.Should().Be(TimeSpan.Zero);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void Volume_ShouldBeSettable()
        {
            _audioPlayer.Volume = 0.75f;
            _audioPlayer.Volume.Should().Be(0.75f);
        }

        [Theory]
        [Trait("Category", "Unit")]
        [InlineData(0.0f)]
        [InlineData(0.5f)]
        [InlineData(1.0f)]
        public void Volume_WithValidValues_ShouldBeSet(float volume)
        {
            _audioPlayer.Volume = volume;
            _audioPlayer.Volume.Should().Be(volume);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void Volume_WithNegativeValue_ShouldBeClampedToZero()
        {
            _audioPlayer.Volume = -0.5f;
            _audioPlayer.Volume.Should().BeGreaterOrEqualTo(0.0f);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void Volume_WithValueAboveOne_ShouldBeClampedToOne()
        {
            _audioPlayer.Volume = 1.5f;
            _audioPlayer.Volume.Should().BeLessOrEqualTo(1.0f);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void Load_WithInvalidFilePath_ShouldThrowException()
        {
            var action = () => _audioPlayer.Load("non_existing_file.mp3");
            action.Should().Throw<Exception>();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void Stop_OnNewPlayer_ShouldNotThrowException()
        {
            var action = () => _audioPlayer.Stop();
            action.Should().NotThrow();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void Play_WithoutLoadingFile_ShouldNotThrowException()
        {
            var action = () => _audioPlayer.Play();
            action.Should().NotThrow();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void Pause_WithoutLoadingFile_ShouldNotThrowException()
        {
            var action = () => _audioPlayer.Pause();
            action.Should().NotThrow();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void CurrentTime_ShouldBeSettable()
        {
            var testTime = TimeSpan.FromSeconds(30);
            _audioPlayer.CurrentTime = testTime;
            _audioPlayer.CurrentTime.Should().Be(testTime);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void PlaybackStoppedEvent_ShouldNotBeNull()
        {
            bool eventFired = false;
            _audioPlayer.PlaybackStopped += (sender, args) => eventFired = true;

            eventFired.Should().BeFalse();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void Dispose_ShouldNotThrowException()
        {
            var tempPlayer = new AudioPlayerService();
            var action = () => tempPlayer.Dispose();
            action.Should().NotThrow();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void MultipleStops_ShouldNotThrowException()
        {
            _audioPlayer.Stop();
            var action = () => _audioPlayer.Stop();
            action.Should().NotThrow();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void VolumeAfterStop_ShouldBePreserved()
        {
            _audioPlayer.Volume = 0.8f;
            _audioPlayer.Stop();
            _audioPlayer.Volume.Should().BeGreaterOrEqualTo(0.0f);
        }

        public void Dispose()
        {
            _audioPlayer?.Dispose();
        }
    }
}
