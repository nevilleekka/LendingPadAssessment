namespace Data.Connections.Base;

public abstract record DatabaseConnection
{
    public abstract string ConnectionString { get; init; }
}

