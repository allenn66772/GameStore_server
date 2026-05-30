using Gamestore.Api.Dtos;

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

//Get  /Games/1
app.MapGet("/games/{id}",(int id) => games.Find(game => game.Id == id));

app.Run();
