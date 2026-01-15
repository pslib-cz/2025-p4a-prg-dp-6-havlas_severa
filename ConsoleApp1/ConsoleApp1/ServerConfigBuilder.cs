namespace ConsoleApp1;

/// <summary>
/// Fluent Builder pro vytváøení ServerConfig.
/// Vyžaduje povinné parametry pøed vytvoøením finální konfigurace.
/// </summary>
public class ServerConfigBuilder
{
    // Výchozí hodnoty pro volitelné parametry
    private const bool DefaultEncryption = false;
    private const int DefaultMaxConnections = 100;
    private const int DefaultTimeout = 30;
    private const bool DefaultLogging = false;

    /// <summary>
    /// Statická tovární metoda pro zahájení konfigurace.
    /// Vynucuje zadání povinných parametrù.
    /// </summary>
    public static IServerConfigBuilderWithPort WithServerAddress(string serverAddress)
    {
        if (string.IsNullOrWhiteSpace(serverAddress))
            throw new ArgumentException("Server address cannot be null or empty.", nameof(serverAddress));

        return new BuilderWithAddress(serverAddress);
    }

    // Privátní implementace builderu
    private class BuilderWithAddress : IServerConfigBuilderWithPort
    {
        private readonly string _serverAddress;

        public BuilderWithAddress(string serverAddress)
        {
            _serverAddress = serverAddress;
        }

        public IServerConfigBuilderOptional OnPort(int port)
        {
            if (port < 1 || port > 65535)
                throw new ArgumentOutOfRangeException(nameof(port), "Port must be between 1 and 65535.");

            return new BuilderWithRequiredParams(_serverAddress, port);
        }
    }

    private class BuilderWithRequiredParams : IServerConfigBuilderOptional
    {
        private readonly string _serverAddress;
        private readonly int _port;
        private bool _encryptionEnabled = DefaultEncryption;
        private int _maxConnections = DefaultMaxConnections;
        private int _timeoutSeconds = DefaultTimeout;
        private bool _loggingEnabled = DefaultLogging;

        public BuilderWithRequiredParams(string serverAddress, int port)
        {
            _serverAddress = serverAddress;
            _port = port;
        }

        public IServerConfigBuilderOptional WithEncryption()
        {
            _encryptionEnabled = true;
            return this;
        }

        public IServerConfigBuilderOptional WithMaxConnections(int maxConnections)
        {
            if (maxConnections < 1)
                throw new ArgumentOutOfRangeException(nameof(maxConnections), "Max connections must be at least 1.");

            _maxConnections = maxConnections;
            return this;
        }

        public IServerConfigBuilderOptional WithTimeout(int timeoutSeconds)
        {
            if (timeoutSeconds < 1)
                throw new ArgumentOutOfRangeException(nameof(timeoutSeconds), "Timeout must be at least 1 second.");

            _timeoutSeconds = timeoutSeconds;
            return this;
        }

        public IServerConfigBuilderOptional WithLogging()
        {
            _loggingEnabled = true;
            return this;
        }

        public ServerConfig Build()
        {
            return new ServerConfig(
                _serverAddress,
                _port,
                _encryptionEnabled,
                _maxConnections,
                _timeoutSeconds,
                _loggingEnabled
            );
        }
    }
}

/// <summary>
/// Interface vynucující zadání portu jako druhého povinného parametru.
/// </summary>
public interface IServerConfigBuilderWithPort
{
    IServerConfigBuilderOptional OnPort(int port);
}

/// <summary>
/// Interface pro volitelné parametry a finální vytvoøení konfigurace.
/// </summary>
public interface IServerConfigBuilderOptional
{
    IServerConfigBuilderOptional WithEncryption();
    IServerConfigBuilderOptional WithMaxConnections(int maxConnections);
    IServerConfigBuilderOptional WithTimeout(int timeoutSeconds);
    IServerConfigBuilderOptional WithLogging();
    ServerConfig Build();
}
