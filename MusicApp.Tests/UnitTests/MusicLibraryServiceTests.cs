using FluentAssertions;
using MusicApp.Models;
using MusicApp.Services;
using Xunit;

namespace MusicApp.Tests.UnitTests
{
    public class MusicLibraryServiceTests : IDisposable
    {
        private readonly MusicLibraryService _service;
        private readonly List<int> _createdTrackIds = new List<int>();

        public MusicLibraryServiceTests()
        {
            _service = new MusicLibraryService();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetAllTracks_ShouldReturnList()
        {
            var tracks = _service.GetAllTracks();

            tracks.Should().NotBeNull();
            tracks.Should().BeOfType<List<Track>>();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetAllTracks_ShouldReturnOrderedByTitle()
        {
            var tracks = _service.GetAllTracks();

            if (tracks.Count > 1)
            {
                var orderedTitles = tracks.Select(t => t.Title).ToList();
                var sortedTitles = orderedTitles.OrderBy(t => t).ToList();

                orderedTitles.Should().BeEquivalentTo(sortedTitles, options => options.WithStrictOrdering());
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetTrackById_WithValidId_ShouldReturnTrack()
        {
            var allTracks = _service.GetAllTracks();

            if (allTracks.Count > 0)
            {
                var existingTrack = allTracks.First();
                var track = _service.GetTrackById(existingTrack.TrackId);

                track.Should().NotBeNull();
                track!.TrackId.Should().Be(existingTrack.TrackId);
                track.Title.Should().Be(existingTrack.Title);
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void GetTrackById_WithInvalidId_ShouldReturnNull()
        {
            var track = _service.GetTrackById(-999);

            track.Should().BeNull();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void SearchTracks_WithExistingText_ShouldReturnMatches()
        {
            var allTracks = _service.GetAllTracks();

            if (allTracks.Count > 0)
            {
                var searchText = allTracks.First().Title.Substring(0, 3);
                var results = _service.SearchTracks(searchText);

                results.Should().NotBeNull();
                results.Should().Contain(t =>
                    t.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    t.Artist.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    t.Album.Contains(searchText, StringComparison.OrdinalIgnoreCase));
            }
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void SearchTracks_WithNonExistingText_ShouldReturnEmptyList()
        {
            var results = _service.SearchTracks("ZZZZZZZZZ_NOT_EXISTING_TEXT");

            results.Should().NotBeNull();
            results.Should().BeEmpty();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public void SearchTracks_ShouldBeCaseInsensitive()
        {
            var allTracks = _service.GetAllTracks();

            if (allTracks.Count > 0)
            {
                var originalText = allTracks.First().Title.Substring(0, 3);
                var upperCaseResults = _service.SearchTracks(originalText.ToUpper());
                var lowerCaseResults = _service.SearchTracks(originalText.ToLower());

                upperCaseResults.Should().HaveCount(lowerCaseResults.Count);
            }
        }

        [Theory]
        [Trait("Category", "Unit")]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("a")]
        public void SearchTracks_WithVariousInputs_ShouldNotThrow(string searchText)
        {
            var action = () => _service.SearchTracks(searchText);

            action.Should().NotThrow();
        }

        public void Dispose()
        {
            foreach (var trackId in _createdTrackIds)
            {
                try
                {
                    _service.DeleteTrack(trackId);
                }
                catch { }
            }
        }
    }
}
