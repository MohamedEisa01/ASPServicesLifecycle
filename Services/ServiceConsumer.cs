namespace ServicesLifecycle.Services;

/// <summary>
/// Demonstrates how services with different lifetimes are injected.
/// This service consumes all three types of services to show their behavior.
/// </summary>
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

    /// <summary>
    /// Returns information about all injected services
    /// </summary>
    public object GetServiceInfo()
    {
        return new
        {
            Transient = new 
            { 
                _transient.Id, 
                _transient.CreatedAt,
                Message = _transient.GetMessage()
            },
            Scoped = new 
            { 
                _scoped.Id, 
                _scoped.CreatedAt,
                Message = _scoped.GetMessage()
            },
            Singleton = new 
            { 
                _singleton.Id, 
                _singleton.CreatedAt,
                Message = _singleton.GetMessage()
            },
            RequestTime = DateTime.Now
        };
    }

    /// <summary>
    /// Returns just the service IDs for comparison
    /// </summary>
    public object GetServiceIds()
    {
        return new
        {
            TransientId = _transient.Id,
            ScopedId = _scoped.Id,
            SingletonId = _singleton.Id
        };
    }
}
