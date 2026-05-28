using ActorContracts;
using Dapr.Actors;
using Dapr.Actors.Client;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://0.0.0.0:8080");

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
	service = "FrontendApi",
	endpoints = new[]
	{
		"POST /demo/{actorId}",
		"GET /demo/{actorId}"
	}
}));

app.MapPost("/demo/{actorId}", async (string actorId, DemoRequest request) =>
{
	var counterActor = ActorProxy.Create<ICounterActor>(new ActorId(actorId), "CounterActor");
	var greetingActor = ActorProxy.Create<IGreetingActor>(new ActorId(actorId), "GreetingActor");

	var total = await counterActor.AddAsync(request.Amount);
	var message = await greetingActor.ComposeGreetingAsync(request.Name, total);

	return Results.Ok(new DemoResponse(actorId, request.Name, request.Amount, total, message));
});

app.MapGet("/demo/{actorId}", async (string actorId) =>
{
	var counterActor = ActorProxy.Create<ICounterActor>(new ActorId(actorId), "CounterActor");
	var greetingActor = ActorProxy.Create<IGreetingActor>(new ActorId(actorId), "GreetingActor");

	var total = await counterActor.GetCountAsync();
	var snapshot = await greetingActor.GetSnapshotAsync();

	return Results.Ok(new ActorStateResponse(
		actorId,
		total,
		snapshot.LastName,
		snapshot.TotalGreetings,
		snapshot.LastMessage));
});

app.Run();

internal sealed record DemoRequest(string Name, int Amount = 1);

internal sealed record DemoResponse(string ActorId, string Name, int AmountAdded, int TotalCount, string Message);

internal sealed record ActorStateResponse(
	string ActorId,
	int TotalCount,
	string? LastName,
	int TotalGreetings,
	string LastMessage);
