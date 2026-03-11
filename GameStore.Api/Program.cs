using GameStore.APi.Dtos;

const string GetGameEndpointName = "GetGame";

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();


List<GameDto> games = [
    new (1, "Street Fighter 2", "Fighting", 19.99M, new DateOnly(1992, 7, 15)),
    new (2, "Final Fantasy 7 Rebirth", "RPG", 69.99M, new DateOnly(2024, 2, 29)),
    new (3, "Astro Bot", "Platformer", 59.99M, new DateOnly(2024, 9, 6))
];
//GET /games
app.MapGet("/games", () => games);



//Get /game/1
app.MapGet("/games/{id}", (int id) =>
{
    var game = games.Find(game => game.id == id);

    return game is null ? Results.NotFound() :
    Results.Ok(game);
})
.WithName(GetGameEndpointName);

//POST /games
app.MapPost("/games", (CreategameDto newGame) =>
{
    GameDto game = new(
    games.Count + 1,
    newGame.Name,
    newGame.Genre,
    newGame.Price,
    newGame.ReleaseDate
    );

    games.Add(game);

    return Results.CreatedAtRoute(GetGameEndpointName, new{id =game.id}, game );
});

//PUT/games
app.MapPut("/games/{id}", (int id, UpdatedgameDto updatedgame) =>
{
    var index = games.FindIndex(games => games.id == id);

    if(index == -1)
    {
        return Results.NotFound();
    }
    games[index] = new GameDto(
        id,
        updatedgame.Name,
        updatedgame.Genre,
        updatedgame.Price,
        updatedgame.ReleaseDate
    );
    return Results.NoContent();


});

//DELETE/game/1

app.MapDelete("/games/{id}", (int id) =>
{
    games.RemoveAll(game =>game.id == id);

    return Results.NoContent();
});

app.Run();
