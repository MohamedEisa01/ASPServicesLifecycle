# ASP.NET Core Service Lifecycle Demo

This project demonstrates the three different service lifetimes available in ASP.NET Core's dependency injection system.

## 🎯 Overview

ASP.NET Core provides three service lifetimes that control how long service instances live and when they are disposed:

1. **Transient** - New instance every time
2. **Scoped** - One instance per HTTP request  
3. **Singleton** - One instance for the entire application lifetime

## 🏗️ Service Lifetimes Explained

### 1. Transient Services
- **Lifetime**: New instance created every time the service is requested
- **Use Case**: Lightweight, stateless services
- **Memory**: Most expensive in terms of memory and performance
- **Thread Safety**: Not required (new instance each time)

```csharp
builder.Services.AddTransient<EmailService>();
builder.Services.AddTransient<ValidationService>();
builder.Services.AddTransient<CalculatorService>();
```

### 2. Scoped Services
- **Lifetime**: One instance per HTTP request
- **Use Case**: Business logic services, database contexts
- **Memory**: Balanced approach - most commonly used
- **Thread Safety**: Not required (one instance per request)

```csharp
builder.Services.AddScoped<DbContext>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<OrderService>();
```

### 3. Singleton Services
- **Lifetime**: One instance for the entire application lifetime
- **Use Case**: Configuration, caching, logging
- **Memory**: Most efficient
- **Thread Safety**: **Required** (shared across all requests)

```csharp
builder.Services.AddSingleton<IConfiguration>();
builder.Services.AddSingleton<ILogger>();
builder.Services.AddSingleton<CacheService>();
```

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK or later
- Visual Studio 2022 or VS Code
- REST Client extension (for VS Code)

### Installation

1. Clone the repository:
```bash
git clone <your-repo-url>
cd ServicesLifecycle
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Run the application:
```bash
dotnet run
```

4. Open your browser to `https://localhost:7130` or `http://localhost:5203`

## 🧪 Testing Service Lifetimes

### Using REST Client (VS Code)

1. Install the REST Client extension in VS Code
2. Open `ServicesLifecycle.http` file
3. Click "Send Request" above any endpoint
4. Compare the results to see how different lifetimes behave

### Available Endpoints

- `GET /` - Welcome message
- `GET /services` - Shows service instances through dependency injection
- `GET /services-direct` - Shows service instances with direct injection
- `GET /weatherforecast` - Original sample endpoint

### Expected Behavior

#### Transient Services
- **Different instance every time** - even within the same request
- ID and CreatedAt will be different each call
- Memory usage increases with each request

#### Scoped Services  
- **Same instance within one HTTP request**
- Different instances for different requests
- Disposed at the end of each request
- ID will be the same within a request, different across requests

#### Singleton Services
- **Same instance across all requests and users**
- ID and CreatedAt remain constant
- Survives until application restart
- Must be thread-safe

## 📁 Project Structure

```
ServicesLifecycle/
├── Controllers/           # API Controllers
├── Services/             # Example service classes
│   ├── TransientService.cs
│   ├── ScopedService.cs
│   ├── SingletonService.cs
│   └── ServiceConsumer.cs
├── Program.cs            # Service registration and configuration
├── ServicesLifecycle.http # REST Client test file
├── appsettings.json      # Application settings
└── README.md            # This file
```

## 💡 Key Concepts

### Service Registration
Services are registered in `Program.cs` using the builder pattern:

```csharp
var builder = WebApplication.CreateBuilder(args);

// Register services with different lifetimes
builder.Services.AddTransient<TransientService>();
builder.Services.AddScoped<ScopedService>();
builder.Services.AddSingleton<SingletonService>();
```

### Dependency Injection
Services are automatically injected into constructors:

```csharp
public class ServiceConsumer
{
    private readonly TransientService _transient;
    private readonly ScopedService _scoped;
    private readonly SingletonService _singleton;

    public ServiceConsumer(
        TransientService transient,
        ScopedService scoped,
        SingletonService singleton)
    {
        _transient = transient;
        _scoped = scoped;
        _singleton = singleton;
    }
}
```

### Service Disposal
- **Transient**: Disposed immediately after use
- **Scoped**: Disposed at the end of HTTP request
- **Singleton**: Disposed when application shuts down

## 🔍 Best Practices

### When to Use Each Lifetime

| Lifetime | Use For | Avoid For |
|----------|---------|-----------|
| **Transient** | Stateless services, utilities, validators | Database contexts, expensive operations |
| **Scoped** | Business logic, database operations, per-request state | Configuration, caching |
| **Singleton** | Configuration, caching, logging | Services with request-specific data |

### Thread Safety Considerations
- **Transient**: No concerns (new instance each time)
- **Scoped**: No concerns (one per request)
- **Singleton**: **Must be thread-safe** (shared across requests)

### Memory Management
- **Transient**: Highest memory usage
- **Scoped**: Balanced approach
- **Singleton**: Lowest memory usage

## 🧪 Experiment Ideas

1. **Compare Request Behavior**: Make multiple requests to `/services` and compare the IDs
2. **Test Concurrent Requests**: Use tools like Postman to send multiple concurrent requests
3. **Memory Profiling**: Use dotMemory or similar tools to see memory usage differences
4. **Add Custom Services**: Create your own services with different lifetimes

## 📚 Additional Resources

- [ASP.NET Core Dependency Injection](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection)
- [Service Lifetimes](https://docs.microsoft.com/en-us/dotnet/core/extensions/dependency-injection#service-lifetimes)
- [Best Practices for Dependency Injection](https://docs.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines)

## 🤝 Contributing

Feel free to submit issues and enhancement requests!

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

---

**Happy Learning! 🚀**

*This project is designed to help developers understand ASP.NET Core service lifetimes through practical examples and hands-on testing.*
