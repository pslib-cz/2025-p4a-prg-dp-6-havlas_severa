namespace ConsoleApp1;

/// <summary>
/// Immutable tøída reprezentující finální konfiguraci serveru.
/// Objekt se po vytvoøení nemùže mìnit.
/// </summary>
public class ServerConfig
{
    // Povinné parametry
    public string ServerAddress { get; }
    public int Port { get; }

    // Volitelné parametry s výchozími hodnotami
    public bool EncryptionEnabled { get; }
    public int MaxConnections { get; }
    public int TimeoutSeconds { get; }
    public bool LoggingEnabled { get; }

    // Konstruktor je internal - lze volat pouze z builderu ve stejném namespace
    internal ServerConfig(
        string serverAddress,
        int port,
        bool encryptionEnabled,
        int maxConnections,
        int timeoutSeconds,
        bool loggingEnabled)
    {
        ServerAddress = serverAddress;
        Port = port;
        EncryptionEnabled = encryptionEnabled;
        MaxConnections = maxConnections;
        TimeoutSeconds = timeoutSeconds;
        LoggingEnabled = loggingEnabled;
    }

    public override string ToString()
    {
        return $"Server Configuration:\n" +
               $"  Address: {ServerAddress}:{Port}\n" +
               $"  Encryption: {(EncryptionEnabled ? "Enabled" : "Disabled")}\n" +
               $"  Max Connections: {MaxConnections}\n" +
               $"  Timeout: {TimeoutSeconds}s\n" +
               $"  Logging: {(LoggingEnabled ? "Enabled" : "Disabled")}";
    }
}
