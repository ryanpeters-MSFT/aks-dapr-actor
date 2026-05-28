using ActorContracts;
using Dapr.Actors.Runtime;
using Microsoft.Extensions.Logging;

namespace CounterActorService.Actors;

public sealed class CounterActor(ActorHost host, ILogger<CounterActor> logger) : Actor(host), ICounterActor
{
    private const string StateName = "count";

    public async Task<int> AddAsync(int value)
    {
        var current = await StateManager.TryGetStateAsync<int>(StateName);
        var currentValue = current.HasValue ? current.Value : 0;
        var next = currentValue + value;

        logger.LogInformation("[CounterActor] AddAsync actorId={ActorId} amount={Amount} current={Current} next={Next}", Id.GetId(), value, currentValue, next);

        await StateManager.SetStateAsync(StateName, next);

        logger.LogInformation("[CounterActor] AddAsync completed actorId={ActorId} persistedCount={PersistedCount}", Id.GetId(), next);

        return next;
    }

    public async Task<int> GetCountAsync()
    {
        var current = await StateManager.TryGetStateAsync<int>(StateName);
        var currentValue = current.HasValue ? current.Value : 0;

        logger.LogInformation("[CounterActor] GetCountAsync actorId={ActorId} count={Count}", Id.GetId(), currentValue);

        return currentValue;
    }
}