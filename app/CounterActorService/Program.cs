using CounterActorService.Actors;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://0.0.0.0:8080");
builder.Services.AddActors(options =>
{
	options.Actors.RegisterActor<CounterActor>();
});

var app = builder.Build();

app.MapActorsHandlers();
app.MapGet("/", () => Results.Ok(new
{
	service = "CounterActorService",
	actorType = nameof(CounterActor)
}));

app.Run();
