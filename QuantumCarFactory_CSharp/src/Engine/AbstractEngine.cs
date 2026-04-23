namespace QuantumCarFactory.Engine
{
    /// <summary>
    /// Provides shared state and default behaviour for all concrete engines.
    /// Concrete engines only need to supply <see cref="EngineName"/> and
    /// override <see cref="OnSpeedChanged"/> if their routing logic differs.
    /// </summary>
    public abstract class AbstractEngine : IEngine
    {
        protected int  _speed;
        protected bool _isRunning;

        // ── IEngine Properties ────────────────────────────────────────────────
        public int  Speed     => _speed;
        public bool IsRunning => _isRunning;
        public abstract string EngineName { get; }

        // ── Lifecycle ─────────────────────────────────────────────────────────
        public virtual void Start()
        {
            _speed     = 0;
            _isRunning = true;
            Console.WriteLine($"[{EngineName}] Engine started. Speed = 0 km/h");
        }

        public virtual void Stop()
        {
            _speed     = 0;
            _isRunning = false;
            Console.WriteLine($"[{EngineName}] Engine stopped.");
        }

        // ── Speed Adjustment ─────────────────────────────────────────────────
        public virtual void Increase()
        {
            _speed++;
            Console.WriteLine($"[{EngineName}] Internal speed increased to {_speed} km/h");
        }

        public virtual void Decrease()
        {
            if (_speed > 0) _speed--;
            Console.WriteLine($"[{EngineName}] Internal speed decreased to {_speed} km/h");
        }

        /// <summary>
        /// Default implementation: steps internal speed toward <paramref name="carSpeed"/>
        /// one km/h at a time using <see cref="Increase"/> / <see cref="Decrease"/>.
        /// </summary>
        public virtual void OnSpeedChanged(int carSpeed)
        {
            if (!_isRunning) return;

            int diff = carSpeed - _speed;
            if (diff > 0)
                for (int i = 0; i < diff;  i++) Increase();
            else
                for (int i = 0; i < -diff; i++) Decrease();
        }
    }
}
