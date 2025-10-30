using FluentAssertions;
using MusicApp.Database;
using Npgsql;
using Xunit;

namespace MusicApp.Tests.IntegrationTests
{
    public class DatabaseIntegrationTests
    {
        [Fact]
        [Trait("Category", "Integration")]
        public void DatabaseConnection_ShouldBeSuccessful()
        {
            var result = DatabaseHelper.TestConnection();
            result.Should().BeTrue();
        }

        [Fact]
        [Trait("Category", "Integration")]
        public void Database_ShouldHaveTracksTable()
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = "SELECT EXISTS (SELECT FROM information_schema.tables WHERE table_name = 'tracks')";
            using var cmd = new NpgsqlCommand(query, connection);
            var exists = (bool)cmd.ExecuteScalar()!;

            exists.Should().BeTrue();
        }

        [Fact]
        [Trait("Category", "Integration")]
        public void Database_ShouldHavePlaylistsTable()
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = "SELECT EXISTS (SELECT FROM information_schema.tables WHERE table_name = 'playlists')";
            using var cmd = new NpgsqlCommand(query, connection);
            var exists = (bool)cmd.ExecuteScalar()!;

            exists.Should().BeTrue();
        }

        [Fact]
        [Trait("Category", "Integration")]
        public void Database_ShouldHavePlaylistTracksTable()
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = "SELECT EXISTS (SELECT FROM information_schema.tables WHERE table_name = 'playlist_tracks')";
            using var cmd = new NpgsqlCommand(query, connection);
            var exists = (bool)cmd.ExecuteScalar()!;

            exists.Should().BeTrue();
        }

        [Fact]
        [Trait("Category", "Integration")]
        public void Database_ShouldHavePlayerStateTable()
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = "SELECT EXISTS (SELECT FROM information_schema.tables WHERE table_name = 'player_state')";
            using var cmd = new NpgsqlCommand(query, connection);
            var exists = (bool)cmd.ExecuteScalar()!;

            exists.Should().BeTrue();
        }

        [Fact]
        [Trait("Category", "Integration")]
        public void Database_ShouldHavePlaybackHistoryTable()
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = "SELECT EXISTS (SELECT FROM information_schema.tables WHERE table_name = 'playback_history')";
            using var cmd = new NpgsqlCommand(query, connection);
            var exists = (bool)cmd.ExecuteScalar()!;

            exists.Should().BeTrue();
        }

        [Fact]
        [Trait("Category", "Integration")]
        public void Database_ShouldHaveAppSettingsTable()
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = "SELECT EXISTS (SELECT FROM information_schema.tables WHERE table_name = 'app_settings')";
            using var cmd = new NpgsqlCommand(query, connection);
            var exists = (bool)cmd.ExecuteScalar()!;

            exists.Should().BeTrue();
        }

        [Fact]
        [Trait("Category", "Integration")]
        public void TracksTable_ShouldHaveCorrectColumns()
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = @"
                SELECT column_name
                FROM information_schema.columns
                WHERE table_name = 'tracks'
                ORDER BY ordinal_position";

            using var cmd = new NpgsqlCommand(query, connection);
            using var reader = cmd.ExecuteReader();

            var columns = new List<string>();
            while (reader.Read())
            {
                columns.Add(reader.GetString(0));
            }

            columns.Should().Contain(new[] { "track_id", "file_path", "title", "artist", "album", "duration", "genre", "year", "added_date" });
        }

        [Fact]
        [Trait("Category", "Integration")]
        public void PlaylistsTable_ShouldHaveCorrectColumns()
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = @"
                SELECT column_name
                FROM information_schema.columns
                WHERE table_name = 'playlists'
                ORDER BY ordinal_position";

            using var cmd = new NpgsqlCommand(query, connection);
            using var reader = cmd.ExecuteReader();

            var columns = new List<string>();
            while (reader.Read())
            {
                columns.Add(reader.GetString(0));
            }

            columns.Should().Contain(new[] { "playlist_id", "name", "description", "created_date", "modified_date" });
        }

        [Fact]
        [Trait("Category", "Integration")]
        public void Database_ShouldHaveUniqueConstraintOnFilePath()
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = @"
                SELECT COUNT(*)
                FROM information_schema.table_constraints
                WHERE table_name = 'tracks'
                AND constraint_type = 'UNIQUE'
                AND constraint_name LIKE '%file_path%'";

            using var cmd = new NpgsqlCommand(query, connection);
            var count = Convert.ToInt32(cmd.ExecuteScalar()!);

            count.Should().BeGreaterThan(0);
        }

        [Fact]
        [Trait("Category", "Integration")]
        public void Database_ShouldHaveForeignKeyConstraints()
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = @"
                SELECT COUNT(*)
                FROM information_schema.table_constraints
                WHERE table_name = 'playlist_tracks'
                AND constraint_type = 'FOREIGN KEY'";

            using var cmd = new NpgsqlCommand(query, connection);
            var count = Convert.ToInt32(cmd.ExecuteScalar()!);

            count.Should().Be(2);
        }

        [Fact]
        [Trait("Category", "Integration")]
        public void Database_ShouldHaveIndexOnTrackTitle()
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = @"
                SELECT COUNT(*)
                FROM pg_indexes
                WHERE tablename = 'tracks'
                AND indexname = 'idx_tracks_title'";

            using var cmd = new NpgsqlCommand(query, connection);
            var count = Convert.ToInt32(cmd.ExecuteScalar()!);

            count.Should().Be(1);
        }

        [Fact]
        [Trait("Category", "Integration")]
        public void PlayerStateTable_ShouldHaveDefaultRow()
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = "SELECT COUNT(*) FROM player_state WHERE state_id = 1";
            using var cmd = new NpgsqlCommand(query, connection);
            var count = Convert.ToInt32(cmd.ExecuteScalar()!);

            count.Should().Be(1);
        }

        [Fact]
        [Trait("Category", "Integration")]
        public void Database_ShouldHaveDefaultPlaylist()
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = "SELECT COUNT(*) FROM playlists WHERE name = 'Все треки'";
            using var cmd = new NpgsqlCommand(query, connection);
            var count = Convert.ToInt32(cmd.ExecuteScalar()!);

            count.Should().BeGreaterThan(0);
        }

        [Fact]
        [Trait("Category", "Integration")]
        public void TracksTable_InsertAndDelete_ShouldWork()
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string insertQuery = @"
                INSERT INTO tracks (file_path, title, artist, album, duration)
                VALUES (@path, @title, @artist, @album, @duration)
                RETURNING track_id";

            using var insertCmd = new NpgsqlCommand(insertQuery, connection);
            insertCmd.Parameters.AddWithValue("path", $"/test/path_{Guid.NewGuid()}.mp3");
            insertCmd.Parameters.AddWithValue("title", "Test Track");
            insertCmd.Parameters.AddWithValue("artist", "Test Artist");
            insertCmd.Parameters.AddWithValue("album", "Test Album");
            insertCmd.Parameters.AddWithValue("duration", 180);

            var trackId = (int)insertCmd.ExecuteScalar()!;
            trackId.Should().BeGreaterThan(0);

            string deleteQuery = "DELETE FROM tracks WHERE track_id = @trackId";
            using var deleteCmd = new NpgsqlCommand(deleteQuery, connection);
            deleteCmd.Parameters.AddWithValue("trackId", trackId);
            var rowsAffected = deleteCmd.ExecuteNonQuery();

            rowsAffected.Should().Be(1);
        }

        [Fact]
        [Trait("Category", "Integration")]
        public void PlaylistTracksTable_CascadeDelete_ShouldWork()
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string insertTrackQuery = @"
                INSERT INTO tracks (file_path, title, artist, album, duration)
                VALUES (@path, @title, @artist, @album, @duration)
                RETURNING track_id";

            using var trackCmd = new NpgsqlCommand(insertTrackQuery, connection);
            trackCmd.Parameters.AddWithValue("path", $"/test/cascade_{Guid.NewGuid()}.mp3");
            trackCmd.Parameters.AddWithValue("title", "Cascade Test");
            trackCmd.Parameters.AddWithValue("artist", "Test");
            trackCmd.Parameters.AddWithValue("album", "Test");
            trackCmd.Parameters.AddWithValue("duration", 100);
            var trackId = (int)trackCmd.ExecuteScalar()!;

            string insertPlaylistQuery = @"
                INSERT INTO playlists (name, description)
                VALUES (@name, @desc)
                RETURNING playlist_id";

            using var playlistCmd = new NpgsqlCommand(insertPlaylistQuery, connection);
            playlistCmd.Parameters.AddWithValue("name", $"Cascade Test {Guid.NewGuid()}");
            playlistCmd.Parameters.AddWithValue("desc", "Test");
            var playlistId = (int)playlistCmd.ExecuteScalar()!;

            string insertRelationQuery = @"
                INSERT INTO playlist_tracks (playlist_id, track_id)
                VALUES (@playlistId, @trackId)";

            using var relationCmd = new NpgsqlCommand(insertRelationQuery, connection);
            relationCmd.Parameters.AddWithValue("playlistId", playlistId);
            relationCmd.Parameters.AddWithValue("trackId", trackId);
            relationCmd.ExecuteNonQuery();

            string deletePlaylistQuery = "DELETE FROM playlists WHERE playlist_id = @playlistId";
            using var deletePlaylistCmd = new NpgsqlCommand(deletePlaylistQuery, connection);
            deletePlaylistCmd.Parameters.AddWithValue("playlistId", playlistId);
            deletePlaylistCmd.ExecuteNonQuery();

            string checkRelationQuery = "SELECT COUNT(*) FROM playlist_tracks WHERE playlist_id = @playlistId";
            using var checkCmd = new NpgsqlCommand(checkRelationQuery, connection);
            checkCmd.Parameters.AddWithValue("playlistId", playlistId);
            var count = Convert.ToInt32(checkCmd.ExecuteScalar()!);

            count.Should().Be(0);

            string deleteTrackQuery = "DELETE FROM tracks WHERE track_id = @trackId";
            using var deleteTrackCmd = new NpgsqlCommand(deleteTrackQuery, connection);
            deleteTrackCmd.Parameters.AddWithValue("trackId", trackId);
            deleteTrackCmd.ExecuteNonQuery();
        }
    }
}
