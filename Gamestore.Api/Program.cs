using Gamestore.Api.Dtos;

const string  GetGameEndpointName ="GetGame";

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<GameDTo> games = [
    new(
        1,"Need For Speed","Racing",20.15M,new DateOnly (2005,7,15)
    ),
    new(
        2,"Assasin's Creed","Fighting",19.99M,new DateOnly (2005,7,15)
    ),
    new(
        3,"GTA Vice City","Arcade",19.99M,new DateOnly(2005,7,15)
    )
]; 

// GET /games
app.MapGet("/games", () => games);

// const string  GetGameEndpointName ="GetGame";

//Get  /Games/1
app.MapGet("/games/{id}",(int id) => games.Find(game => game.Id == id))
.WithName(GetGameEndpointName);



//POST  /Games
 app.MapPost("/games",(CreateGameDto newGame) =>
 {
    GameDTo game= new(
        games.Count+1 ,
        newGame.Name,
        newGame.Genre,
        newGame.Price,
        newGame.ReleaseDate
    );

    games.Add(game);

    return Results.CreatedAtRoute(GetGameEndpointName,new {id=game.Id}, game);
     
 });

 //Updated gmaES
app.MapPut("/games/update/{id}", (int id, UpdateGameDto updatedGame) =>
{
    var index = games.FindIndex(game => game.Id == id);

    if (index == -1)
        return Results.NotFound();

    games[index] = new GameDTo(
        id,
        updatedGame.Name,
        updatedGame.Genre,
        updatedGame.Price,
        updatedGame.ReleaseDate
    );

    return Results.NoContent();
});

//delete games
app.MapDelete("/games/delete/{id}",(int id) =>
{
    var index=games.FindIndex(games => games.Id == id);
    if (index ==-1)
    return Results.NotFound();
    games.RemoveAt(index);
    return Results.NoContent();
});

app.Run();
