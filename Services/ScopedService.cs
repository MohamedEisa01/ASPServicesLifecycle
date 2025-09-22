namespace ServicesLifecycle.Services;

/// <summary>
/// Demonstrates Scoped service lifetime.
/// One instance is created per HTTP request and shared throughout the request.
/// </summary>
public class ScopedService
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
        return $"Scoped Service - ID: {Id}, Created: {CreatedAt:HH:mm:ss.fff}";
    }
}
