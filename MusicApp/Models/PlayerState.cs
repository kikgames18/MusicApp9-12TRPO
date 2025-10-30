namespace MusicApp.Models
{
    public class PlayerState
    {
        public int StateId { get; set; }
        public int? CurrentTrackId { get; set; }
        public int? CurrentPlaylistId { get; set; }
        public double PositionSeconds { get; set; }
        public double Volume { get; set; }
        public bool IsShuffle { get; set; }
        public bool IsRepeat { get; set; }
    }
}
