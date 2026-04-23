using QuantumCarFactory.Engine;

namespace QuantumCarFactory.Vehicle
{
    /// <summary>
    /// Represents a Quantum car.
    ///
    /// The engine is injected via the constructor (Strategy pattern) and can be
    /// swapped at runtime via <see cref="ReplaceEngine"/>, provided the car is
    /// fully stopped first.
    ///
    /// Speed rules:
    ///   • <see cref="Start"/>      — resets speed to 0 and starts the engine.
    ///   • <see cref="Stop"/>       — only succeeds when speed == 0.
    ///   • <see cref="Accelerate"/> — adds 20 km/h per call, capped at 200 km/h.
    ///   • <see cref="Brake"/>      — subtracts 20 km/h per call, floored at 0.
    ///
    /// After every speed change the car calls <see cref="IEngine.OnSpeedChanged"/>
    /// so the engine can track the car's current speed.
    /// </summary>
    public class Car
    {
        private const int MaxSpeed   = 200;
        private const int SpeedStep  = 20;

        private IEngine _engine;
        private int     _speed;
        private bool    _engineStarted;

        public Car(IEngine engine)
        {
            _engine        = engine ?? throw new ArgumentNullException(nameof(engine));
            _speed         = 0;
            _engineStarted = false;
        }

        // ── Public Properties ─────────────────────────────────────────────────
        public int     Speed          => _speed;
        public IEngine Engine         => _engine;
        public bool    EngineStarted  => _engineStarted;

        // ── Core Operations ───────────────────────────────────────────────────

        /// <summary>Starts the engine at speed 0.</summary>
        public void Start()
        {
            if (_engineStarted)
            {
                Console.WriteLine("[Car] Engine is already running.");
                return;
            }
            _speed = 0;
            _engine.Start();
            _engineStarted = true;
            Console.WriteLine($"[Car] Car started. Current speed: {_speed} km/h");
        }

        /// <summary>
        /// Stops the engine.  The car must be at speed 0 first.
        /// </summary>
        public void Stop()
        {
            if (!_engineStarted)
            {
                Console.WriteLine("[Car] Engine is not running.");
                return;
            }
            if (_speed != 0)
            {
                Console.WriteLine($"[Car] Cannot stop — current speed is {_speed} km/h. Please brake to 0 first.");
                return;
            }
            _engine.Stop();
            _engineStarted = false;
            Console.WriteLine("[Car] Car stopped.");
        }

        /// <summary>Increases speed by 20 km/h (max 200) and notifies the engine.</summary>
        public void Accelerate()
        {
            if (!_engineStarted)
            {
                Console.WriteLine("[Car] Cannot accelerate — engine not started.");
                return;
            }
            if (_speed >= MaxSpeed)
            {
                Console.WriteLine($"[Car] Already at maximum speed: {MaxSpeed} km/h.");
                return;
            }
            _speed = Math.Min(_speed + SpeedStep, MaxSpeed);
            Console.WriteLine($"[Car] Accelerating... Speed: {_speed} km/h");
            _engine.OnSpeedChanged(_speed);
        }

        /// <summary>Decreases speed by 20 km/h (min 0) and notifies the engine.</summary>
        public void Brake()
        {
            if (!_engineStarted)
            {
                Console.WriteLine("[Car] Cannot brake — engine not started.");
                return;
            }
            if (_speed == 0)
            {
                Console.WriteLine("[Car] Already at 0 km/h.");
                return;
            }
            _speed = Math.Max(_speed - SpeedStep, 0);
            Console.WriteLine($"[Car] Braking... Speed: {_speed} km/h");
            _engine.OnSpeedChanged(_speed);
        }

        // ── Engine Replacement ────────────────────────────────────────────────

        /// <summary>
        /// Replaces the installed engine with <paramref name="newEngine"/>.
        /// The car must be fully stopped (speed = 0, engine off) before calling this.
        /// </summary>
        public void ReplaceEngine(IEngine newEngine)
        {
            if (newEngine == null) throw new ArgumentNullException(nameof(newEngine));
            if (_engineStarted)
            {
                Console.WriteLine("[Car] Stop the car before replacing the engine.");
                return;
            }
            Console.WriteLine($"[Car] Replacing engine: {_engine.EngineName} → {newEngine.EngineName}");
            _engine = newEngine;
        }

        public override string ToString() =>
            $"Car{{ Engine={_engine.EngineName}, Speed={_speed}, Running={_engineStarted} }}";
    }
}
