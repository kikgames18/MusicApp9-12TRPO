-- ============================================
-- Скрипт создания базы данных и таблиц
-- для музыкального приложения
-- ============================================

-- Создание базы данных (выполнить от имени postgres)
-- CREATE DATABASE music_app_db
-- WITH OWNER = postgres
-- ENCODING = 'UTF8'
-- CONNECTION LIMIT = -1;

-- Подключиться к базе данных music_app_db и выполнить следующие команды:

-- ============================================
-- Таблица: Плейлисты
-- ============================================
CREATE TABLE IF NOT EXISTS playlists (
    playlist_id SERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    description TEXT,
    created_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    modified_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- ============================================
-- Таблица: Треки
-- ============================================
CREATE TABLE IF NOT EXISTS tracks (
    track_id SERIAL PRIMARY KEY,
    file_path TEXT NOT NULL UNIQUE,
    title VARCHAR(255) NOT NULL,
    artist VARCHAR(255),
    album VARCHAR(255),
    duration INTEGER, -- в секундах
    genre VARCHAR(100),
    year INTEGER,
    added_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- ============================================
-- Таблица: Связь треков и плейлистов
-- ============================================
CREATE TABLE IF NOT EXISTS playlist_tracks (
    playlist_track_id SERIAL PRIMARY KEY,
    playlist_id INTEGER NOT NULL,
    track_id INTEGER NOT NULL,
    track_order INTEGER DEFAULT 0,
    added_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (playlist_id) REFERENCES playlists(playlist_id) ON DELETE CASCADE,
    FOREIGN KEY (track_id) REFERENCES tracks(track_id) ON DELETE CASCADE,
    UNIQUE(playlist_id, track_id)
);

-- ============================================
-- Таблица: Настройки приложения
-- ============================================
CREATE TABLE IF NOT EXISTS app_settings (
    setting_id SERIAL PRIMARY KEY,
    setting_key VARCHAR(100) NOT NULL UNIQUE,
    setting_value TEXT,
    modified_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- ============================================
-- Таблица: История воспроизведения
-- ============================================
CREATE TABLE IF NOT EXISTS playback_history (
    history_id SERIAL PRIMARY KEY,
    track_id INTEGER NOT NULL,
    played_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    play_count INTEGER DEFAULT 1,
    FOREIGN KEY (track_id) REFERENCES tracks(track_id) ON DELETE CASCADE
);

-- ============================================
-- Таблица: Сохраненное состояние плеера
-- ============================================
CREATE TABLE IF NOT EXISTS player_state (
    state_id SERIAL PRIMARY KEY,
    current_track_id INTEGER,
    current_playlist_id INTEGER,
    position_seconds DOUBLE PRECISION DEFAULT 0,
    volume DOUBLE PRECISION DEFAULT 0.5,
    is_shuffle BOOLEAN DEFAULT FALSE,
    is_repeat BOOLEAN DEFAULT FALSE,
    last_updated TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (current_track_id) REFERENCES tracks(track_id) ON DELETE SET NULL,
    FOREIGN KEY (current_playlist_id) REFERENCES playlists(playlist_id) ON DELETE SET NULL
);

-- Вставка начального состояния плеера
INSERT INTO player_state (state_id, volume)
VALUES (1, 0.5)
ON CONFLICT DO NOTHING;

-- ============================================
-- Индексы для оптимизации запросов
-- ============================================
CREATE INDEX IF NOT EXISTS idx_tracks_title ON tracks(title);
CREATE INDEX IF NOT EXISTS idx_tracks_artist ON tracks(artist);
CREATE INDEX IF NOT EXISTS idx_tracks_album ON tracks(album);
CREATE INDEX IF NOT EXISTS idx_playlist_tracks_playlist ON playlist_tracks(playlist_id);
CREATE INDEX IF NOT EXISTS idx_playlist_tracks_track ON playlist_tracks(track_id);
CREATE INDEX IF NOT EXISTS idx_playback_history_track ON playback_history(track_id);

-- ============================================
-- Функция для обновления modified_date
-- ============================================
CREATE OR REPLACE FUNCTION update_modified_date()
RETURNS TRIGGER AS $$
BEGIN
    NEW.modified_date = CURRENT_TIMESTAMP;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

-- Триггеры для автоматического обновления modified_date
CREATE TRIGGER trigger_update_playlists_modified
BEFORE UPDATE ON playlists
FOR EACH ROW
EXECUTE FUNCTION update_modified_date();

CREATE TRIGGER trigger_update_settings_modified
BEFORE UPDATE ON app_settings
FOR EACH ROW
EXECUTE FUNCTION update_modified_date();

-- ============================================
-- Начальные данные
-- ============================================

-- Создание плейлиста по умолчанию
INSERT INTO playlists (name, description)
VALUES ('Все треки', 'Плейлист со всеми добавленными треками')
ON CONFLICT DO NOTHING;

-- Настройки по умолчанию
INSERT INTO app_settings (setting_key, setting_value) VALUES
('theme', 'Light'),
('last_folder', ''),
('equalizer_preset', 'Flat')
ON CONFLICT (setting_key) DO NOTHING;
