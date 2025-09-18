using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);
var dbConn = builder.Configuration.GetConnectionString("GameStore");
builder.Services.AddSqlite<GameStoreContext>(dbConn);
var app = builder.Build();

app.RegisterGamesEndpoints();
app.MigrateDb();

app.Run();
