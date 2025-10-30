using MusicApp.Database;
using MusicApp.Models;
using Npgsql;
using System;

namespace MusicApp.Services
{
    public class PlayerStateService
    {
        public PlayerState? LoadPlayerState()
        {
            try
            {
                using var connection = DatabaseHelper.GetConnection();
                connection.Open();

                string query = "SELECT * FROM player_state WHERE state_id = 1";
                using var cmd = new NpgsqlCommand(query, connection);
                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new PlayerState
                    {
                        StateId = reader.GetInt32(0),
                        CurrentTrackId = reader.IsDBNull(1) ? null : reader.GetInt32(1),
                        CurrentPlaylistId = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                        PositionSeconds = reader.GetDouble(3),
                        Volume = reader.GetDouble(4),
                        IsShuffle = reader.GetBoolean(5),
                        IsRepeat = reader.GetBoolean(6)
                    };
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки состояния плеера: {ex.Message}");
            }

            return null;
        }

        public void SavePlayerState(PlayerState state)
        {
            try
            {
                using var connection = DatabaseHelper.GetConnection();
                connection.Open();

                string query = @"
                    UPDATE player_state
                    SET current_track_id = @trackId,
                        current_playlist_id = @playlistId,
                        position_seconds = @position,
                        volume = @volume,
                        is_shuffle = @shuffle,
                        is_repeat = @repeat,
                        last_updated = CURRENT_TIMESTAMP
                    WHERE state_id = 1";

                using var cmd = new NpgsqlCommand(query, connection);
                cmd.Parameters.AddWithValue("trackId", state.CurrentTrackId.HasValue ? (object)state.CurrentTrackId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("playlistId", state.CurrentPlaylistId.HasValue ? (object)state.CurrentPlaylistId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("position", state.PositionSeconds);
                cmd.Parameters.AddWithValue("volume", state.Volume);
                cmd.Parameters.AddWithValue("shuffle", state.IsShuffle);
                cmd.Parameters.AddWithValue("repeat", state.IsRepeat);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка сохранения состояния плеера: {ex.Message}");
            }
        }

        public void AddToHistory(int trackId)
        {
            try
            {
                using var connection = DatabaseHelper.GetConnection();
                connection.Open();

                string query = @"
                    INSERT INTO playback_history (track_id, played_date, play_count)
                    VALUES (@trackId, CURRENT_TIMESTAMP, 1)";

                using var cmd = new NpgsqlCommand(query, connection);
                cmd.Parameters.AddWithValue("trackId", trackId);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
            }
        }
    }
}
