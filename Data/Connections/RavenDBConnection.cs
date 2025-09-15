namespace Data.Connections;

public record RavenDBConnection
{
    public string ServerURL { get; set; } = "http://127.0.0.1:8080";
    public string DatabaseName { get; set; } = "LendingPad";
    public string CertificatePath { get; set; } = @".pfx";
}
