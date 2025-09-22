namespace ServicesLifecycle.Services;

/// <summary>
/// Demonstrates Transient service lifetime.
/// A new instance is created every time this service is requested.
/// </summary>
public class TransientService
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
        return $"Transient Service - ID: {Id}, Created: {CreatedAt:HH:mm:ss.fff}";
    }
}
