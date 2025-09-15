using Data.Connections.Base;

namespace Data.Connections;

public record InMemoryDBConnection:DatabaseConnection
{
    public string DatabaseName { get; init; } = "LendingPad";
    public override string ConnectionString { get; init; }
}

