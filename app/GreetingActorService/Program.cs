using GreetingActorService.Actors;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://0.0.0.0:8080");
builder.Services.AddActors(options =>
{
	options.Actors.RegisterActor<GreetingActor>();
});

var app = builder.Build();

app.MapActorsHandlers();
app.MapGet("/", () => Results.Ok(new
{
	service = "GreetingActorService",
	actorType = nameof(GreetingActor)
}));

app.Run();
