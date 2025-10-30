using MusicApp.Database;
using MusicApp.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TagLib;

namespace MusicApp.Services
{
    public class MusicLibraryService
    {
        public List<Track> GetAllTracks()
        {
            var tracks = new List<Track>();

            try
            {
                using var connection = DatabaseHelper.GetConnection();
                connection.Open();

                string query = "SELECT * FROM tracks ORDER BY title";
                using var cmd = new NpgsqlCommand(query, connection);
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
                System.Windows.MessageBox.Show($"Ошибка загрузки треков: {ex.Message}");
            }

            return tracks;
        }

        public Track? AddTrack(string filePath)
        {
            if (!System.IO.File.Exists(filePath))
                return null;

            try
            {
                var file = TagLib.File.Create(filePath);

                string title = string.IsNullOrEmpty(file.Tag.Title) ? Path.GetFileNameWithoutExtension(filePath) : file.Tag.Title;
                string artist = string.IsNullOrEmpty(file.Tag.FirstPerformer) ? "Unknown Artist" : file.Tag.FirstPerformer;
                string album = string.IsNullOrEmpty(file.Tag.Album) ? "" : file.Tag.Album;
                string genre = file.Tag.FirstGenre ?? "";
                int? year = file.Tag.Year > 0 ? (int)file.Tag.Year : null;
                int duration = (int)file.Properties.Duration.TotalSeconds;

                using var connection = DatabaseHelper.GetConnection();
                connection.Open();

                string checkQuery = "SELECT track_id FROM tracks WHERE file_path = @filePath";
                using var checkCmd = new NpgsqlCommand(checkQuery, connection);
                checkCmd.Parameters.AddWithValue("filePath", filePath);
                var existingId = checkCmd.ExecuteScalar();

                if (existingId != null)
                {
                    return GetTrackById((int)existingId);
                }

                string insertQuery = @"
                    INSERT INTO tracks (file_path, title, artist, album, duration, genre, year)
                    VALUES (@filePath, @title, @artist, @album, @duration, @genre, @year)
                    RETURNING track_id";

                using var cmd = new NpgsqlCommand(insertQuery, connection);
                cmd.Parameters.AddWithValue("filePath", filePath);
                cmd.Parameters.AddWithValue("title", title);
                cmd.Parameters.AddWithValue("artist", artist);
                cmd.Parameters.AddWithValue("album", album);
                cmd.Parameters.AddWithValue("duration", duration);
                cmd.Parameters.AddWithValue("genre", genre);
                cmd.Parameters.AddWithValue("year", year.HasValue ? (object)year.Value : DBNull.Value);

                int trackId = (int)cmd.ExecuteScalar()!;

                return GetTrackById(trackId);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка добавления трека: {ex.Message}");
                return null;
            }
        }

        public void DeleteTrack(int trackId)
        {
            try
            {
                using var connection = DatabaseHelper.GetConnection();
                connection.Open();

                string query = "DELETE FROM tracks WHERE track_id = @trackId";
                using var cmd = new NpgsqlCommand(query, connection);
                cmd.Parameters.AddWithValue("trackId", trackId);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка удаления трека: {ex.Message}");
            }
        }

        public Track? GetTrackById(int trackId)
        {
            try
            {
                using var connection = DatabaseHelper.GetConnection();
                connection.Open();

                string query = "SELECT * FROM tracks WHERE track_id = @trackId";
                using var cmd = new NpgsqlCommand(query, connection);
                cmd.Parameters.AddWithValue("trackId", trackId);
                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Track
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
                    };
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки трека: {ex.Message}");
            }

            return null;
        }

        public List<Track> SearchTracks(string searchText)
        {
            var tracks = new List<Track>();

            try
            {
                using var connection = DatabaseHelper.GetConnection();
                connection.Open();

                string query = @"
                    SELECT * FROM tracks
                    WHERE LOWER(title) LIKE LOWER(@search)
                       OR LOWER(artist) LIKE LOWER(@search)
                       OR LOWER(album) LIKE LOWER(@search)
                    ORDER BY title";

                using var cmd = new NpgsqlCommand(query, connection);
                cmd.Parameters.AddWithValue("search", $"%{searchText}%");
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
                System.Windows.MessageBox.Show($"Ошибка поиска: {ex.Message}");
            }

            return tracks;
        }
    }
}
