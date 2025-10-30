# Документация по тестированию музыкального приложения

## Обзор

Данный документ описывает комплексную систему тестирования для музыкального проигрывателя, включая алгоритмы проверки данных и логики программы.

## Структура тестов

```
MusicApp.Tests/
├── MusicApp.Tests.csproj
├── UnitTests/
│   ├── MusicLibraryServiceTests.cs
│   ├── PlaylistServiceTests.cs
│   ├── PlayerStateServiceTests.cs
│   ├── AudioPlayerServiceTests.cs
│   └── ModelTests.cs
├── IntegrationTests/
│   └── DatabaseIntegrationTests.cs
└── TEST_DOCUMENTATION.md
```

## Используемые фреймворки и библиотеки

- **xUnit 2.8.0** - основной фреймворк для тестирования
- **FluentAssertions 6.12.0** - выразительные утверждения
- **Moq 4.20.70** - библиотека для создания mock-объектов
- **Npgsql 8.0.3** - подключение к PostgreSQL

## Категории тестов

### 1. Unit Tests (Модульные тесты)

Тестируют отдельные компоненты в изоляции от внешних зависимостей.

#### 1.1 MusicLibraryServiceTests

**Цель:** Проверка корректности работы сервиса библиотеки музыки.

**Алгоритмы тестирования:**

- **GetAllTracks_ShouldReturnList**
  - Проверяет, что метод возвращает список треков
  - Проверяет корректный тип возвращаемого значения

- **GetAllTracks_ShouldReturnOrderedByTitle**
  - Получает все треки из БД
  - Сравнивает порядок с отсортированным списком
  - Проверяет сортировку по названию

- **GetTrackById_WithValidId_ShouldReturnTrack**
  - Получает существующий трек из БД
  - Запрашивает трек по его ID
  - Сверяет все поля с оригиналом

- **GetTrackById_WithInvalidId_ShouldReturnNull**
  - Запрашивает трек с несуществующим ID (-999)
  - Проверяет возврат null

- **SearchTracks_WithExistingText_ShouldReturnMatches**
  - Берет подстроку из названия существующего трека
  - Выполняет поиск
  - Проверяет наличие результатов
  - Проверяет соответствие результатов поисковому запросу

- **SearchTracks_WithNonExistingText_ShouldReturnEmptyList**
  - Ищет несуществующий текст
  - Проверяет пустой результат

- **SearchTracks_ShouldBeCaseInsensitive**
  - Выполняет поиск в верхнем и нижнем регистрах
  - Сравнивает количество результатов

- **SearchTracks_WithVariousInputs_ShouldNotThrow**
  - Теория с различными входными данными (пустая строка, пробелы, один символ)
  - Проверяет отсутствие исключений

#### 1.2 PlaylistServiceTests

**Цель:** Проверка функционала управления плейлистами.

**Алгоритмы тестирования:**

- **GetAllPlaylists_ShouldReturnList**
  - Проверяет возврат списка
  - Проверяет наличие дефолтного плейлиста "Все треки"

- **CreatePlaylist_WithValidName_ShouldCreatePlaylist**
  - Создает плейлист с уникальным именем
  - Проверяет все поля созданного плейлиста
  - Очищает данные после теста

- **CreatePlaylist_WithEmptyDescription_ShouldCreatePlaylist**
  - Создает плейлист без описания
  - Проверяет пустое описание

- **DeletePlaylist_WithValidId_ShouldDeletePlaylist**
  - Создает тестовый плейлист
  - Удаляет его
  - Проверяет отсутствие в БД

- **GetPlaylistTracks_WithEmptyPlaylist_ShouldReturnEmptyList**
  - Создает пустой плейлист
  - Проверяет пустой список треков

- **AddTrackToPlaylist_WithValidIds_ShouldAddTrack**
  - Создает плейлист
  - Добавляет существующий трек
  - Проверяет наличие трека в плейлисте

- **AddTrackToPlaylist_DuplicateTrack_ShouldNotAddTwice**
  - Добавляет один трек дважды
  - Проверяет, что трек присутствует только один раз

- **RemoveTrackFromPlaylist_WithValidIds_ShouldRemoveTrack**
  - Добавляет трек в плейлист
  - Удаляет трек
  - Проверяет отсутствие трека

#### 1.3 PlayerStateServiceTests

**Цель:** Проверка сохранения и загрузки состояния плеера.

**Алгоритмы тестирования:**

- **LoadPlayerState_ShouldReturnPlayerState**
  - Загружает состояние
  - Проверяет корректность всех полей
  - Проверяет диапазон громкости (0-1)

- **SavePlayerState_ShouldPersistData**
  - Сохраняет исходное состояние
  - Сохраняет тестовое состояние
  - Загружает и сверяет все поля
  - Восстанавливает исходное состояние

- **SavePlayerState_WithNullTrackId_ShouldSaveCorrectly**
  - Сохраняет состояние с null значениями
  - Проверяет корректность null полей

- **SavePlayerState_WithDifferentVolumes_ShouldSaveCorrectly**
  - Теория с различными значениями громкости (0.0, 0.5, 1.0)
  - Проверяет сохранение каждого значения

- **AddToHistory_ShouldNotThrowException**
  - Добавляет запись в историю
  - Проверяет отсутствие исключений

#### 1.4 AudioPlayerServiceTests

**Цель:** Проверка логики аудио-плеера.

**Алгоритмы тестирования:**

- **NewAudioPlayer_InitialState_Tests**
  - Проверяет начальное состояние плеера
  - IsPlaying должен быть false
  - IsPaused должен быть false
  - CurrentTime должен быть 0
  - TotalTime должен быть 0

- **Volume_Tests**
  - Проверяет установку громкости
  - Теория с валидными значениями (0.0, 0.5, 1.0)
  - Проверяет ограничение минимума (негативные значения → 0)
  - Проверяет ограничение максимума (>1 → 1)

- **Load_WithInvalidFilePath_ShouldThrowException**
  - Пытается загрузить несуществующий файл
  - Проверяет генерацию исключения

- **OperationsWithoutFile_ShouldNotThrow**
  - Play, Pause, Stop без загруженного файла
  - Проверяет отсутствие исключений

- **CurrentTime_ShouldBeSettable**
  - Устанавливает позицию воспроизведения
  - Проверяет установленное значение

- **Dispose_ShouldNotThrowException**
  - Проверяет корректное освобождение ресурсов

#### 1.5 ModelTests

**Цель:** Проверка моделей данных.

**Алгоритмы тестирования:**

- **Track_DurationFormatted_Tests**
  - Теория с различными длительностями
  - Проверяет форматирование в мм:сс
  - Тестовые случаи: 0→"00:00", 59→"00:59", 125→"02:05"

- **Track_DisplayInfo_ShouldCombineArtistAndTitle**
  - Проверяет формат "Исполнитель - Название"

- **Track_DefaultValues_Tests**
  - Проверяет пустые строки по умолчанию
  - Проверяет nullable поля (Year)

- **Playlist_Tests**
  - Проверяет инициализацию пустого списка треков
  - Проверяет возможность добавления треков

- **PlayerState_Tests**
  - Проверяет все свойства
  - Проверяет nullable поля
  - Теории для Volume и PositionSeconds с различными значениями

### 2. Integration Tests (Интеграционные тесты)

Тестируют взаимодействие компонентов с реальной базой данных.

#### 2.1 DatabaseIntegrationTests

**Цель:** Проверка структуры и функциональности базы данных.

**Алгоритмы тестирования:**

- **DatabaseConnection_ShouldBeSuccessful**
  - Проверяет возможность подключения к БД
  - Использует DatabaseHelper.TestConnection()

- **Database_ShouldHave_*_Table**
  - Для каждой таблицы проверяет существование
  - Таблицы: tracks, playlists, playlist_tracks, player_state, playback_history, app_settings

- **TracksTable_ShouldHaveCorrectColumns**
  - Получает список столбцов таблицы tracks
  - Проверяет наличие всех необходимых столбцов
  - Столбцы: track_id, file_path, title, artist, album, duration, genre, year, added_date

- **PlaylistsTable_ShouldHaveCorrectColumns**
  - Проверяет структуру таблицы playlists
  - Столбцы: playlist_id, name, description, created_date, modified_date

- **Database_ShouldHaveUniqueConstraintOnFilePath**
  - Проверяет наличие UNIQUE constraint на file_path
  - Предотвращает дублирование файлов

- **Database_ShouldHaveForeignKeyConstraints**
  - Проверяет наличие 2 внешних ключей в playlist_tracks
  - На playlist_id и track_id

- **Database_ShouldHaveIndexOnTrackTitle**
  - Проверяет наличие индекса idx_tracks_title
  - Для оптимизации поиска

- **PlayerStateTable_ShouldHaveDefaultRow**
  - Проверяет наличие записи с state_id = 1
  - Необходимо для работы приложения

- **Database_ShouldHaveDefaultPlaylist**
  - Проверяет наличие плейлиста "Все треки"

- **TracksTable_InsertAndDelete_ShouldWork**
  - Создает тестовый трек
  - Проверяет успешную вставку (track_id > 0)
  - Удаляет трек
  - Проверяет успешное удаление (1 затронутая строка)

- **PlaylistTracksTable_CascadeDelete_ShouldWork**
  - Создает трек, плейлист и связь
  - Удаляет плейлист
  - Проверяет каскадное удаление связи из playlist_tracks
  - Очищает тестовые данные

## Запуск тестов

### Из Visual Studio 2022

1. Откройте Test Explorer (Test → Test Explorer)
2. Нажмите "Run All Tests" для запуска всех тестов
3. Или выберите конкретные тесты для запуска

### Из командной строки

```bash
# Запустить все тесты
dotnet test

# Запустить только Unit тесты
dotnet test --filter "Category=Unit"

# Запустить только Integration тесты
dotnet test --filter "Category=Integration"

# Запустить тесты с подробным выводом
dotnet test --logger "console;verbosity=detailed"
```

## Покрытие тестами

### Модели (Models)
- ✅ Track - 100%
- ✅ Playlist - 100%
- ✅ PlayerState - 100%

### Сервисы (Services)
- ✅ MusicLibraryService - основные операции
- ✅ PlaylistService - полное покрытие
- ✅ PlayerStateService - полное покрытие
- ✅ AudioPlayerService - логика плеера

### База данных
- ✅ Структура таблиц
- ✅ Ограничения (constraints)
- ✅ Индексы
- ✅ Каскадное удаление
- ✅ Дефолтные значения

## Требования к тестовой среде

1. **PostgreSQL 18** должен быть запущен
2. База данных **music_app_db** должна быть создана
3. Должен быть выполнен скрипт **database_setup.sql**
4. Подключение с параметрами:
   - Host: localhost
   - Port: 5432
   - Username: postgres
   - Password: 123

## Лучшие практики

1. **Изоляция тестов** - каждый тест очищает созданные данные
2. **Использование IDisposable** - для автоматической очистки
3. **Явные имена тестов** - понятно что тестируется
4. **Trait атрибуты** - для категоризации тестов
5. **Theory тесты** - для проверки множества сценариев
6. **FluentAssertions** - для читаемых утверждений

## Типичные проблемы и решения

### Тесты не запускаются
- Проверьте подключение к PostgreSQL
- Убедитесь, что база данных создана и настроена

### Тесты падают из-за данных
- Очистите тестовые данные вручную
- Пересоздайте базу данных из скрипта

### Интеграционные тесты медленные
- Это нормально, они работают с реальной БД
- Запускайте их реже, чем unit-тесты

## Расширение тестов

### Добавление новых тестов

1. Создайте новый файл в соответствующей папке (UnitTests/IntegrationTests)
2. Унаследуйте от IDisposable если нужна очистка
3. Используйте атрибуты [Fact] для одиночных тестов
4. Используйте атрибуты [Theory] для параметризованных тестов
5. Добавьте [Trait("Category", "Unit")] или "Integration"

### Пример нового теста

```csharp
[Fact]
[Trait("Category", "Unit")]
public void MyNewTest_WithCondition_ShouldBehaveCorrectly()
{
    // Arrange - подготовка
    var service = new MyService();

    // Act - действие
    var result = service.DoSomething();

    // Assert - проверка
    result.Should().NotBeNull();
    result.Should().Be(expectedValue);
}
```

## Метрики качества

### Целевые показатели
- Покрытие кода: > 80%
- Успешность тестов: 100%
- Время выполнения Unit тестов: < 5 секунд
- Время выполнения Integration тестов: < 30 секунд

### Текущие показатели
- ✅ Все критические компоненты покрыты тестами
- ✅ Тесты проверяют корректность данных
- ✅ Тесты проверяют логику программы
- ✅ Тесты проверяют граничные случаи
- ✅ Тесты проверяют обработку ошибок

## Заключение

Данная система тестирования обеспечивает:
- Проверку корректности работы всех сервисов
- Валидацию структуры базы данных
- Тестирование моделей данных
- Проверку логики аудио-плеера
- Автоматическую очистку тестовых данных
- Легкое расширение новыми тестами

Регулярный запуск тестов гарантирует стабильность приложения и помогает выявить проблемы на ранних этапах разработки.
