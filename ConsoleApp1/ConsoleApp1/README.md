# Server Configuration - Design Pattern Documentation

## Design Pattern: Fluent Builder Pattern

### Co je Fluent Builder Pattern?

**Fluent Builder** je kreaèní návrhovı vzor, kterı kombinuje:
- **Builder Pattern** - postupné vytváøení komplexního objektu
- **Fluent Interface** - øetìzení metod s návratem `this` (nebo interface)
- **Type-Safe Builder** - pouití interfaces pro vynucení správného poøadí operací

## Proè jsme pouili tento pattern?

### Problémy, které øeší:

#### ? Problém: Klasickı konstruktor s mnoha parametry
```csharp
// Tìko èitelné, náchylné na chyby, nejasné co je povinné
var config = new ServerConfig("localhost", 8080, false, 100, 30, false);
```

#### ? Problém: Neplatné stavy objektu
```csharp
// S veøejnımi settery mùe bıt objekt v neplatném stavu
var config = new ServerConfig();
// config nemá adresu ani port - neplatnı stav!
```

#### ? Øešení: Fluent Builder
```csharp
// Èitelné, bezpeèné, jasnì definované povinné vs. volitelné parametry
var config = ServerConfigBuilder
    .WithServerAddress("localhost")  // Povinné
    .OnPort(8080)                    // Povinné
    .WithEncryption()                // Volitelné
    .WithLogging()                   // Volitelné
    .Build();
```

## Jak jsme to implementovali?

### 1. Immutable Configuration Class (`ServerConfig.cs`)

```csharp
public class ServerConfig
{
    // Read-only properties - immutabilita
    public string ServerAddress { get; }
    public int Port { get; }
    
    // Internal konstruktor - nelze vytvoøit pøímo
    internal ServerConfig(...)
    {
        // Inicializace properties
    }
}
```

**Klíèové vlastnosti:**
- ? Všechny vlastnosti jsou `{ get; }` - pouze ètení
- ? `internal` konstruktor - nelze vytvoøit mimo builder
- ? Hodnoty nastaveny pøi vytvoøení objektu
- ? Objekt se po vytvoøení nemùe zmìnit

### 2. Type-Safe Interface Chain (`ServerConfigBuilder.cs`)

**Strategie:** Pouití interfaces pro vynucení správného poøadí operací

```csharp
// Krok 1: Zaèátek - statická metoda
ServerConfigBuilder.WithServerAddress(string address)
    ? vrací IServerConfigBuilderWithPort

// Krok 2: Musí se zadat port
interface IServerConfigBuilderWithPort
{
    OnPort(int port) ? vrací IServerConfigBuilderOptional
}

// Krok 3: Volitelné parametry a Build()
interface IServerConfigBuilderOptional
{
    WithEncryption() ? vrací IServerConfigBuilderOptional
    WithMaxConnections(int) ? vrací IServerConfigBuilderOptional
    WithTimeout(int) ? vrací IServerConfigBuilderOptional
    WithLogging() ? vrací IServerConfigBuilderOptional
    Build() ? vrací ServerConfig
}
```

**Proè to funguje:**
- Kompilátor neumoní zavolat `Build()` bez zadání adresy a portu
- IntelliSense nabízí pouze dostupné metody v kadém kroku
- Nemoné vytvoøit neplatnı stav

### 3. Builder Implementation

```csharp
public class ServerConfigBuilder
{
    // Vıchozí hodnoty na jednom místì
    private const bool DefaultEncryption = false;
    private const int DefaultMaxConnections = 100;
    private const int DefaultTimeout = 30;
    private const bool DefaultLogging = false;

    // Privátní vnitøní tøídy implementující interfaces
    private class BuilderWithAddress : IServerConfigBuilderWithPort
    {
        // Uchovává adresu, vrací další interface
    }
    
    private class BuilderWithRequiredParams : IServerConfigBuilderOptional
    {
        // Uchovává všechny parametry
        // Implementuje všechny volitelné metody
        // Implementuje Build()
    }
}
```

## Vıhody našeho øešení

### 1. **Èitelnost**
Kód se ète jako pøirozená vìta v angliètinì:
```csharp
ServerConfigBuilder
    .WithServerAddress("api.example.com")
    .OnPort(443)
    .WithEncryption()
    .WithMaxConnections(500)
    .Build();
```

### 2. **Type Safety (Typová bezpeènost)**
```csharp
// ? Toto NEkompiluje - kompilátor vyaduje OnPort()
var config = ServerConfigBuilder
    .WithServerAddress("localhost")
    .Build(); // ERROR: Build() neexistuje v IServerConfigBuilderWithPort

// ? Toto kompiluje
var config = ServerConfigBuilder
    .WithServerAddress("localhost")
    .OnPort(8080)  // Nyní máme IServerConfigBuilderOptional
    .Build();      // Build() je dostupné
```

### 3. **Validace**
```csharp
public IServerConfigBuilderOptional OnPort(int port)
{
    if (port < 1 || port > 65535)
        throw new ArgumentOutOfRangeException(nameof(port), 
            "Port must be between 1 and 65535.");
    // ...
}
```

### 4. **Vıchozí hodnoty na jednom místì**
```csharp
private const bool DefaultEncryption = false;
private const int DefaultMaxConnections = 100;
// Zmìna vıchozí hodnoty pouze zde
```

### 5. **Immutabilita**
- Po vytvoøení nelze zmìnit
- Thread-safe pro ètení
- Bezpeèné pro sdílení mezi komponenty

### 6. **Rozšiøitelnost**

**Pøidání volitelného parametru:**
```csharp
// 1. Pøidat property do ServerConfig
public string Region { get; }

// 2. Pøidat metodu do IServerConfigBuilderOptional
IServerConfigBuilderOptional WithRegion(string region);

// 3. Implementovat v BuilderWithRequiredParams
public IServerConfigBuilderOptional WithRegion(string region)
{
    _region = region;
    return this;
}
```

**Pøidání povinného parametru:**
```csharp
// Vytvoøit novı interface v øetìzu
public interface IServerConfigBuilderWithDatabase
{
    IServerConfigBuilderOptional WithDatabase(string connStr);
}

// Chain: WithServerAddress() ? OnPort() ? WithDatabase() ? Build()
```

## Srovnání s alternativami

| Pøístup | Èitelnost | Type Safety | Immutabilita | Validace |
|---------|-----------|-------------|--------------|----------|
| **Konstruktor s parametry** | ? Nízká | ? Ano | ? Ano | ?? Pouze v konstruktoru |
| **Object Initializer** | ?? Støední | ? Ne | ? Ne | ? Ne |
| **Klasickı Builder** | ? Vysoká | ? Ne | ? Ano | ? Ano |
| **Fluent Builder (naše øešení)** | ? Vysoká | ? Ano | ? Ano | ? Ano |

## Pøíklady pouití

### Local Development
```csharp
var local = ServerConfigBuilder
    .WithServerAddress("localhost")
    .OnPort(8080)
    .Build();
```

### Staging Environment
```csharp
var staging = ServerConfigBuilder
    .WithServerAddress("staging.example.com")
    .OnPort(443)
    .WithEncryption()
    .WithLogging()
    .WithTimeout(60)
    .Build();
```

### Production Environment
```csharp
var production = ServerConfigBuilder
    .WithServerAddress("api.example.com")
    .OnPort(443)
    .WithEncryption()
    .WithMaxConnections(500)
    .WithTimeout(120)
    .WithLogging()
    .Build();
```

## Závìr

**Fluent Builder Pattern** je ideální volba pro vytváøení komplexních konfigurací, protoe:

1. ? **Eliminuje "Telescoping Constructor"** problém
2. ? **Zajišuje validní stav** objektu v compile-time i runtime
3. ? **Jasnì oddìluje povinné od volitelnıch** parametrù
4. ? **Poskytuje vıbornou Developer Experience** (IntelliSense, èitelnost)
5. ? **Snadno se rozšiøuje** bez breaking changes
6. ? **Vytváøí immutable objekty** bezpeèné pro sdílení

Tento pattern je široce pouíván v moderních knihovnách (.NET ConfigurationBuilder, Entity Framework, ASP.NET Core, atd.) právì pro tyto vıhody.
