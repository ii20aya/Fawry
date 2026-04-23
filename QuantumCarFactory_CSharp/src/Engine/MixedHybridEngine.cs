namespace QuantumCarFactory.Engine
{
    /// <summary>
    /// A hybrid engine that contains both an <see cref="ElectronicEngine"/>
    /// and a <see cref="GasolineEngine"/>.
    ///
    /// Cost-optimisation rule — only ONE sub-engine runs at a time:
    ///   • Speed &lt;  50 km/h  →  Electric engine active
    ///   • Speed &gt;= 50 km/h  →  Gasoline engine active
    /// </summary>
    public class MixedHybridEngine : AbstractEngine
    {
        private const int ElectricThreshold = 50;

        private readonly ElectronicEngine _electricEngine  = new ElectronicEngine();
        private readonly GasolineEngine   _gasolineEngine  = new GasolineEngine();

        public override string EngineName => "MixedHybridEngine";

        // Expose sub-engines for inspection / testing
        public ElectronicEngine ElectricEngine  => _electricEngine;
        public GasolineEngine   GasolineEngine  => _gasolineEngine;

        // ── Lifecycle ─────────────────────────────────────────────────────────

        public override void Start()
        {
            _isRunning = true;
            _speed     = 0;
            // Car starts at 0 → always begin with electric engine
            _electricEngine.Start();
            Console.WriteLine($"[MixedHybridEngine] Started — Electric engine active (speed < {ElectricThreshold} km/h)");
        }

        public override void Stop()
        {
            _isRunning = false;
            _speed     = 0;
            if (_electricEngine.IsRunning)  _electricEngine.Stop();
            if (_gasolineEngine.IsRunning)  _gasolineEngine.Stop();
            Console.WriteLine("[MixedHybridEngine] Stopped.");
        }

        // ── Speed Routing ─────────────────────────────────────────────────────

        /// <summary>
        /// Routes the speed notification to the correct sub-engine based on
        /// the threshold, switching engines when the boundary is crossed.
        /// </summary>
        public override void OnSpeedChanged(int carSpeed)
        {
            if (!_isRunning) return;

            _speed = carSpeed;

            if (carSpeed < ElectricThreshold)
            {
                SwitchToElectricIfNeeded();
                _electricEngine.OnSpeedChanged(carSpeed);
            }
            else
            {
                SwitchToGasolineIfNeeded();
                _gasolineEngine.OnSpeedChanged(carSpeed);
            }
        }

        // ── Increase / Decrease (delegates to active sub-engine) ─────────────

        public override void Increase()
        {
            _speed++;
            ActiveEngine().Increase();
        }

        public override void Decrease()
        {
            if (_speed > 0) _speed--;
            ActiveEngine().Decrease();
        }

        // ── Private Helpers ───────────────────────────────────────────────────

        private void SwitchToElectricIfNeeded()
        {
            if (_electricEngine.IsRunning) return;

            if (_gasolineEngine.IsRunning) _gasolineEngine.Stop();
            _electricEngine.Start();
            Console.WriteLine($"[MixedHybridEngine] Switched to Electric engine (speed < {ElectricThreshold} km/h)");
        }

        private void SwitchToGasolineIfNeeded()
        {
            if (_gasolineEngine.IsRunning) return;

            if (_electricEngine.IsRunning) _electricEngine.Stop();
            _gasolineEngine.Start();
            Console.WriteLine($"[MixedHybridEngine] Switched to Gasoline engine (speed >= {ElectricThreshold} km/h)");
        }

        private IEngine ActiveEngine() =>
            _speed < ElectricThreshold ? (IEngine)_electricEngine : _gasolineEngine;
    }
}
