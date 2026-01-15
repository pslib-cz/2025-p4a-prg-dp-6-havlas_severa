using ConsoleApp1;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

Console.WriteLine("=== SERVER CONFIGURATION EXAMPLES ===\n");

// Lokální vývojové prostředí - minimální konfigurace (pouze povinné parametry)
var localConfig = ServerConfigBuilder
    .WithServerAddress("localhost")
    .OnPort(8080)
    .Build();

Console.WriteLine("--- LOCAL ENVIRONMENT ---");
Console.WriteLine(localConfig);
Console.WriteLine();

// Staging prostředí - s logováním
var stagingConfig = ServerConfigBuilder
    .WithServerAddress("staging.example.com")
    .OnPort(443)
    .WithEncryption()
    .WithLogging()
    .WithTimeout(60)
    .Build();

Console.WriteLine("--- STAGING ENVIRONMENT ---");
Console.WriteLine(stagingConfig);
Console.WriteLine();

// Produkční prostředí - plná konfigurace
var productionConfig = ServerConfigBuilder
    .WithServerAddress("api.example.com")
    .OnPort(443)
    .WithEncryption()
    .WithMaxConnections(500)
    .WithTimeout(120)
    .WithLogging()
    .Build();

Console.WriteLine("--- PRODUCTION ENVIRONMENT ---");
Console.WriteLine(productionConfig);
Console.WriteLine();

// Ukázka čitelnosti - konfigurace se čte jako věta
Console.WriteLine("--- HIGH PERFORMANCE CONFIG ---");
var highPerformanceConfig = ServerConfigBuilder
    .WithServerAddress("fast-api.example.com")
    .OnPort(9090)
    .WithEncryption()
    .WithMaxConnections(1000)
    .WithTimeout(15)
    .WithLogging()
    .Build();

Console.WriteLine(highPerformanceConfig);
Console.WriteLine();

// Ukázka validace - následující kód by vyvolal výjimku:
try
{
    var invalidConfig = ServerConfigBuilder
        .WithServerAddress("test.com")
        .OnPort(99999) // Neplatný port
        .Build();
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"--- VALIDATION ERROR ---");
    Console.WriteLine($"Caught expected exception: {ex.Message}");
}
