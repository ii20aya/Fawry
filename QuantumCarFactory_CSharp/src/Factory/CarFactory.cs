using QuantumCarFactory.Vehicle;
using QuantumCarFactory.Engine;

namespace QuantumCarFactory.Factory
{
    /// <summary>
    /// The single point of car creation and engine replacement (Factory + Singleton).
    ///
    /// Usage:
    /// <code>
    ///   var factory = CarFactory.Instance;
    ///   Car car = factory.CreateCar(EngineType.Hybrid);
    ///   factory.ReplaceEngine(car, EngineType.Gasoline);
    /// </code>
    /// </summary>
    public sealed class CarFactory
    {
        // ── Singleton ─────────────────────────────────────────────────────────
        private static readonly Lazy<CarFactory> _instance =
            new Lazy<CarFactory>(() => new CarFactory());

        public static CarFactory Instance => _instance.Value;

        private CarFactory() { }

        // ── Public API ────────────────────────────────────────────────────────

        /// <summary>Creates a new <see cref="Car"/> fitted with the specified engine.</summary>
        public Car CreateCar(EngineType engineType)
        {
            IEngine engine = BuildEngine(engineType);
            Console.WriteLine($"[CarFactory] New car created with {engine.EngineName}");
            return new Car(engine);
        }

        /// <summary>
        /// Replaces the engine of an existing <paramref name="car"/>.
        /// The car must be fully stopped before calling this.
        /// </summary>
        public void ReplaceEngine(Car car, EngineType engineType)
        {
            IEngine newEngine = BuildEngine(engineType);
            car.ReplaceEngine(newEngine);
            Console.WriteLine($"[CarFactory] Engine replaced successfully → {newEngine.EngineName}");
        }

        // ── Private Helpers ───────────────────────────────────────────────────

        private static IEngine BuildEngine(EngineType engineType) => engineType switch
        {
            EngineType.Gasoline   => new GasolineEngine(),
            EngineType.Electronic => new ElectronicEngine(),
            EngineType.Hybrid     => new MixedHybridEngine(),
            _                     => throw new ArgumentOutOfRangeException(nameof(engineType), engineType, null)
        };
    }
}
