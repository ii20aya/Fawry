namespace QuantumCarFactory.Engine
{
    /// <summary>
    /// Contract that every engine type must fulfil.
    /// The car interacts with engines exclusively through this interface,
    /// making engines trivially swappable (Strategy pattern).
    /// </summary>
    public interface IEngine
    {
        /// <summary>Starts the engine; internal speed is reset to 0.</summary>
        void Start();

        /// <summary>Stops the engine; should only be called when car speed is 0.</summary>
        void Stop();

        /// <summary>
        /// Notified by the car whenever its speed changes.
        /// The engine adjusts its internal speed to match.
        /// </summary>
        void OnSpeedChanged(int carSpeed);

        /// <summary>Increases the engine's internal speed by 1 km/h.</summary>
        void Increase();

        /// <summary>Decreases the engine's internal speed by 1 km/h (floor = 0).</summary>
        void Decrease();

        /// <summary>Returns the engine's current internal speed in km/h.</summary>
        int Speed { get; }

        /// <summary>Returns a human-readable name for display/logging.</summary>
        string EngineName { get; }

        /// <summary>Whether the engine is currently running.</summary>
        bool IsRunning { get; }
    }
}
