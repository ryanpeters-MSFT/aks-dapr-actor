using Dapr.Actors;

namespace ActorContracts;

public interface ICounterActor : IActor
{
    Task<int> AddAsync(int value);

    Task<int> GetCountAsync();
}