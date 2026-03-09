namespace IdleTD.Core
{
    /// <summary>
    /// Marker interface for all services registered with the ServiceLocator.
    /// Implement this on any manager or system that needs to be globally accessible.
    /// </summary>
    public interface IService
    {
        /// <summary>
        /// Called when the service is registered with the ServiceLocator.
        /// Use for initialization that depends on the service being "live".
        /// </summary>
        void Initialize();

        /// <summary>
        /// Called when the service is unregistered or the ServiceLocator is cleared.
        /// Use for cleanup: unsubscribe from events, release resources.
        /// </summary>
        void Shutdown();
    }
}
