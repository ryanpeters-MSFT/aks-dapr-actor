using Dapr.Actors;

namespace ActorContracts;

public interface IGreetingActor : IActor
{
    Task<string> ComposeGreetingAsync(string name, int currentCount);

    Task<GreetingSnapshot> GetSnapshotAsync();
}