using GameStore.Api.Dtos;
using GameStore.Api.Entities;

public static class GameMapping
{
    public static Game ToEntity(this CreateGameDto game, Genre? genre)
    {
        Game g = new()
        {
            Name = game.Name,
            Genre = genre,
            GenreId = game.GenreId,
            Price = game.Price,
            ReleaseDate = game.ReleaseDate

        };
        return g;
    }

    public static GameDto ToDto(this Game game, Genre? genre)
    {
        return new(game.Id, game.Name, game.Genre!.Name, game.Price, game.ReleaseDate);

    }
}