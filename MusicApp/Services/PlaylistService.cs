using MusicApp.Database;
using MusicApp.Models;
using Npgsql;
using System;
using System.Collections.Generic;

namespace MusicApp.Services
{
    public class PlaylistService
    {
        private readonly MusicLibraryService _libraryService = new MusicLibraryService();

        public List<Playlist> GetAllPlaylists()
        {
            var playlists = new List<Playlist>();

            try
            {
                using var connection = DatabaseHelper.GetConnection();
                connection.Open();

                string query = "SELECT * FROM playlists ORDER BY name";
                using var cmd = new NpgsqlCommand(query, connection);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    playlists.Add(new Playlist
                    {
                        PlaylistId = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Description = reader.IsDBNull(2) ? "" : reader.GetString(2),
                        CreatedDate = reader.GetDateTime(3),
                        ModifiedDate = reader.GetDateTime(4)
                    });
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки плейлистов: {ex.Message}");
            }

            return playlists;
        }

        public Playlist? CreatePlaylist(string name, string description = "")
        {
            try
            {
                using var connection = DatabaseHelper.GetConnection();
                connection.Open();

                string query = @"
                    INSERT INTO playlists (name, description)
                    VALUES (@name, @description)
                    RETURNING playlist_id";

                using var cmd = new NpgsqlCommand(query, connection);
                cmd.Parameters.AddWithValue("name", name);
                cmd.Parameters.AddWithValue("description", description);

                int playlistId = (int)cmd.ExecuteScalar()!;
                return GetPlaylistById(playlistId);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка создания плейлиста: {ex.Message}");
                return null;
            }
        }

        public void DeletePlaylist(int playlistId)
        {
            try
            {
                using var connection = DatabaseHelper.GetConnection();
                connection.Open();

                string query = "DELETE FROM playlists WHERE playlist_id = @playlistId";
                using var cmd = new NpgsqlCommand(query, connection);
                cmd.Parameters.AddWithValue("playlistId", playlistId);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка удаления плейлиста: {ex.Message}");
            }
        }

        public Playlist? GetPlaylistById(int playlistId)
        {
            try
            {
                using var connection = DatabaseHelper.GetConnection();
                connection.Open();

                string query = "SELECT * FROM playlists WHERE playlist_id = @playlistId";
                using var cmd = new NpgsqlCommand(query, connection);
                cmd.Parameters.AddWithValue("playlistId", playlistId);
                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Playlist
                    {
                        PlaylistId = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Description = reader.IsDBNull(2) ? "" : reader.GetString(2),
                        CreatedDate = reader.GetDateTime(3),
                        ModifiedDate = reader.GetDateTime(4)
                    };
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки плейлиста: {ex.Message}");
            }

            return null;
        }

        public List<Track> GetPlaylistTracks(int playlistId)
        {
            var tracks = new List<Track>();

            try
            {
                using var connection = DatabaseHelper.GetConnection();
                connection.Open();

                string query = @"
                    SELECT t.* FROM tracks t
                    INNER JOIN playlist_tracks pt ON t.track_id = pt.track_id
                    WHERE pt.playlist_id = @playlistId
                    ORDER BY pt.track_order, t.title";

                using var cmd = new NpgsqlCommand(query, connection);
                cmd.Parameters.AddWithValue("playlistId", playlistId);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    tracks.Add(new Track
                    {
                        TrackId = reader.GetInt32(0),
                        FilePath = reader.GetString(1),
                        Title = reader.GetString(2),
                        Artist = reader.IsDBNull(3) ? "" : reader.GetString(3),
                        Album = reader.IsDBNull(4) ? "" : reader.GetString(4),
                        Duration = reader.IsDBNull(5) ? 0 : reader.GetInt32(5),
                        Genre = reader.IsDBNull(6) ? "" : reader.GetString(6),
                        Year = reader.IsDBNull(7) ? null : reader.GetInt32(7),
                        AddedDate = reader.GetDateTime(8)
                    });
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки треков плейлиста: {ex.Message}");
            }

            return tracks;
        }

        public void AddTrackToPlaylist(int playlistId, int trackId)
        {
            try
            {
                using var connection = DatabaseHelper.GetConnection();
                connection.Open();

                string query = @"
                    INSERT INTO playlist_tracks (playlist_id, track_id, track_order)
                    VALUES (@playlistId, @trackId,
                        (SELECT COALESCE(MAX(track_order), 0) + 1 FROM playlist_tracks WHERE playlist_id = @playlistId))
                    ON CONFLICT (playlist_id, track_id) DO NOTHING";

                using var cmd = new NpgsqlCommand(query, connection);
                cmd.Parameters.AddWithValue("playlistId", playlistId);
                cmd.Parameters.AddWithValue("trackId", trackId);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка добавления трека в плейлист: {ex.Message}");
            }
        }

        public void RemoveTrackFromPlaylist(int playlistId, int trackId)
        {
            try
            {
                using var connection = DatabaseHelper.GetConnection();
                connection.Open();

                string query = "DELETE FROM playlist_tracks WHERE playlist_id = @playlistId AND track_id = @trackId";
                using var cmd = new NpgsqlCommand(query, connection);
                cmd.Parameters.AddWithValue("playlistId", playlistId);
                cmd.Parameters.AddWithValue("trackId", trackId);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка удаления трека из плейлиста: {ex.Message}");
            }
        }
    }
}
