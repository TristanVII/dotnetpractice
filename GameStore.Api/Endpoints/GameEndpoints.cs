using System;
using GameStore.Api.Dtos;

namespace GameStore.Api.Endpoints;

public static class GameEndpoints
{

    private static readonly List<GameDto> games = [
        new GameDto(1, "Game1", "Horror", 20.00M, new DateOnly(1991, 2, 1)),
        new GameDto(2, "Game2", "Funny", 40.00M, new DateOnly(2025, 8, 10)),
        new GameDto(3, "Game3", "Hard", 10.00M, new DateOnly(2001, 2, 3))
    ];

    public static RouteGroupBuilder RegisterGamesEndpoints(this WebApplication app)
    {

        var group = app.MapGroup("games").WithParameterValidation();

        group.MapGet("/", () => games);

        group.MapGet("/{id}", (int id) =>
        {
            GameDto? game = games.Find(g => g.Id == id);

            return game is null ? Results.NotFound(404) : Results.Ok(game);
        })
        .WithName("GetGame");
        group.MapPost("/", (CreateGameDto body) =>
        {
            var game = new GameDto(games.Count + 1, body.Name, body.Genre, body.Price, body.ReleaseDate);
            games.Add(game);
            return Results.CreatedAtRoute("GetGame", new { id = game.Id }, game);
        });

        group.MapPut("/{id}", (int id, UpdateGameDto body) =>
        {

            var index = games.FindIndex(g => g.Id == id);
            if (index == -1)
            {
                return Results.NotFound(404);
            }

            games[index] = new GameDto(
                id,
                body.Name,
                body.Genre,
                body.Price,
                body.ReleaseDate
            );

            return Results.NoContent();

        });

        group.MapDelete("/{id}", (int id) =>
        {
            games.RemoveAll(g => g.Id == id);
            return Results.NoContent();
        });
        return group;
    }

}
