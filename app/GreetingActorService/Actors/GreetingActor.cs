using ActorContracts;
using Dapr.Actors.Runtime;
using Microsoft.Extensions.Logging;

namespace GreetingActorService.Actors;

public sealed class GreetingActor(ActorHost host, ILogger<GreetingActor> logger) : Actor(host), IGreetingActor
{
    private const string LastNameStateName = "lastName";
    private const string TotalGreetingsStateName = "totalGreetings";
    private const string LastMessageStateName = "lastMessage";

    public async Task<string> ComposeGreetingAsync(string name, int currentCount)
    {
        var previousTotalGreetings = await GetTotalGreetingsAsync();
        var totalGreetings = previousTotalGreetings + 1;
        var message = $"Hello {name}, the counter actor is now at {currentCount}. Greeting #{totalGreetings}.";

        logger.LogInformation("[GreetingActor] ComposeGreetingAsync actorId={ActorId} name={Name} counter={Counter} previousGreetings={PreviousGreetings} nextGreetings={NextGreetings}", Id.GetId(), name, currentCount, previousTotalGreetings, totalGreetings);

        await StateManager.SetStateAsync(LastNameStateName, name);
        await StateManager.SetStateAsync(TotalGreetingsStateName, totalGreetings);
        await StateManager.SetStateAsync(LastMessageStateName, message);

        logger.LogInformation("[GreetingActor] ComposeGreetingAsync completed actorId={ActorId} lastName={LastName} message=\"{Message}\"", Id.GetId(), name, message);

        return message;
    }

    public async Task<GreetingSnapshot> GetSnapshotAsync()
    {
        var lastName = await StateManager.TryGetStateAsync<string>(LastNameStateName);
        var totalGreetings = await GetTotalGreetingsAsync();
        var lastMessage = await StateManager.TryGetStateAsync<string>(LastMessageStateName);

        logger.LogInformation("[GreetingActor] GetSnapshotAsync actorId={ActorId} lastName={LastName} totalGreetings={TotalGreetings} hasMessage={HasMessage}", Id.GetId(), lastName.HasValue ? lastName.Value : "<null>", totalGreetings, lastMessage.HasValue);

        return new GreetingSnapshot
        {
            LastName = lastName.HasValue ? lastName.Value : null,
            TotalGreetings = totalGreetings,
            LastMessage = lastMessage.HasValue ? lastMessage.Value : string.Empty
        };
    }

    private async Task<int> GetTotalGreetingsAsync()
    {
        var totalGreetings = await StateManager.TryGetStateAsync<int>(TotalGreetingsStateName);

        return totalGreetings.HasValue ? totalGreetings.Value : 0;
    }
}