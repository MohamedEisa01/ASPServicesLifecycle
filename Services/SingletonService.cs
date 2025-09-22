namespace ServicesLifecycle.Services;

/// <summary>
/// Demonstrates Singleton service lifetime.
/// One instance is created for the entire application lifetime.
/// This service must be thread-safe since it's shared across all requests.
/// </summary>
public class SingletonService
{
    /// <summary>
    /// Unique identifier for this service instance
    /// </summary>
    public Guid Id { get; } = Guid.NewGuid();

    /// <summary>
    /// Timestamp when this instance was created
    /// </summary>
    public DateTime CreatedAt { get; } = DateTime.Now;

    /// <summary>
    /// Returns a message showing the service lifetime behavior
    /// </summary>
    public string GetMessage()
    {
        return $"Singleton Service - ID: {Id}, Created: {CreatedAt:HH:mm:ss.fff}";
    }
}
