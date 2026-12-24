using GameStore.Api.Models;

namespace GameStore.Api.Data;

public class GameStoreData
{
    private const string DefaultImageUri = "https://placeehold.co/100";

    // Use hard-coded GUIDs to stabilize *.http tests
    private readonly List<Genre> _genres =
    [
        new Genre
        {
            Id = new Guid("a1b2c3d4-0001-4000-8000-000000000001"),
            Name = "Action-adventure"
        },
        new Genre
        {
            Id = new Guid("a1b2c3d4-0001-4000-8000-000000000002"),
            Name = "Beat 'em up"
        },
        new Genre
        {
            Id = new Guid("a1b2c3d4-0001-4000-8000-000000000003"),
            Name = "Action role-playing"
        },
        new Genre
        {
            Id = new Guid("a1b2c3d4-0001-4000-8000-000000000004"),
            Name = "Turn-based strategy"
        }
    ];

    private readonly List<Game> _games;

    public GameStoreData()
    {
        // Seeded data in memory
        _games =   [
            new Game
            {
                Id = new Guid("a1b2c3d4-0002-4000-8000-000000000001"),
                Name = "God of War",
                Genre = _genres[0],
                GenreId = _genres[0].Id,
                Price = 59.99m,
                ReleaseDate = new DateOnly(2018, 4, 20),
                Description = "Kratos and his son travel the Norse realms.",
                ImageUri = DefaultImageUri,
                LastUpdatedBy = "admin"
            },
            new Game
            {
                Id = new Guid("a1b2c3d4-0002-4000-8000-000000000002"),
                Name = "Streets of Rage 4",
                Genre = _genres[1],
                GenreId = _genres[1].Id,
                Price = 19.99m,
                ReleaseDate = new DateOnly(2020, 4, 30),
                Description = "A classic side-scrolling brawler returns.",
                ImageUri = DefaultImageUri,
                LastUpdatedBy = "admin"
            },
            new Game
            {
                Id = new Guid("a1b2c3d4-0002-4000-8000-000000000003"),
                Name = "Final Fantasy VII Rebirth",
                Genre = _genres[2],
                GenreId = _genres[2].Id,
                Price = 59.99m,
                ReleaseDate = new DateOnly(2024, 2, 29),
                Description = "Cloud and his allies explore the wider world.",
                ImageUri = DefaultImageUri,
                LastUpdatedBy = "admin"
            }
        ];
    }

    public IEnumerable<Game> GetGames() => _games;
    public Game? GetGame(Guid id)
    {
        return _games.Find(game => game.Id == id);
    }
    public void AddGame(Game game)
    {
        game.Id = Guid.NewGuid();

        _games.Add(game);
    }
    public void RemoveGame(Guid id)
    {
        _games.RemoveAll(game => game.Id == id);
    }

    public IEnumerable<Genre> GetGenres() => _genres;
    public Genre? GetGenre(Guid id)
    {
        return _genres.Find(genre => genre.Id == id);
    }
}
