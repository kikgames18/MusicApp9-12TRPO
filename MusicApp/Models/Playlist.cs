using System;
using System.Collections.Generic;

namespace MusicApp.Models
{
    public class Playlist
    {
        public int PlaylistId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public List<Track> Tracks { get; set; } = new List<Track>();
    }
}
