using ActorContracts;
using Dapr.Actors.Runtime;

namespace GreetingActorService.Actors;

public sealed class GreetingActor(ActorHost host) : Actor(host), IGreetingActor
{
    private const string LastNameStateName = "lastName";
    private const string TotalGreetingsStateName = "totalGreetings";
    private const string LastMessageStateName = "lastMessage";

    public async Task<string> ComposeGreetingAsync(string name, int currentCount)
    {
        var totalGreetings = await GetTotalGreetingsAsync() + 1;
        var message = $"Hello {name}, the counter actor is now at {currentCount}. Greeting #{totalGreetings}.";

        await StateManager.SetStateAsync(LastNameStateName, name);
        await StateManager.SetStateAsync(TotalGreetingsStateName, totalGreetings);
        await StateManager.SetStateAsync(LastMessageStateName, message);

        return message;
    }

    public async Task<GreetingSnapshot> GetSnapshotAsync()
    {
        var lastName = await StateManager.TryGetStateAsync<string>(LastNameStateName);
        var totalGreetings = await GetTotalGreetingsAsync();
        var lastMessage = await StateManager.TryGetStateAsync<string>(LastMessageStateName);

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