namespace ActorContracts;

public sealed class GreetingSnapshot
{
	public string? LastName { get; set; }

	public int TotalGreetings { get; set; }

	public string LastMessage { get; set; } = string.Empty;
}