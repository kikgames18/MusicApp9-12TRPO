using System;

namespace MusicApp.Models
{
    public class Track
    {
        public int TrackId { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Artist { get; set; } = string.Empty;
        public string Album { get; set; } = string.Empty;
        public int Duration { get; set; }
        public string Genre { get; set; } = string.Empty;
        public int? Year { get; set; }
        public DateTime AddedDate { get; set; }

        public string DurationFormatted
        {
            get
            {
                var timeSpan = TimeSpan.FromSeconds(Duration);
                return timeSpan.ToString(@"mm\:ss");
            }
        }

        public string DisplayInfo => $"{Artist} - {Title}";
    }
}
