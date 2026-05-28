using ActorContracts;
using Dapr.Actors.Runtime;

namespace CounterActorService.Actors;

public sealed class CounterActor(ActorHost host) : Actor(host), ICounterActor
{
    private const string StateName = "count";

    public async Task<int> AddAsync(int value)
    {
        var current = await StateManager.TryGetStateAsync<int>(StateName);
        var next = (current.HasValue ? current.Value : 0) + value;

        await StateManager.SetStateAsync(StateName, next);

        return next;
    }

    public async Task<int> GetCountAsync()
    {
        var current = await StateManager.TryGetStateAsync<int>(StateName);

        return current.HasValue ? current.Value : 0;
    }
}