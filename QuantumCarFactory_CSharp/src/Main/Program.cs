using QuantumCarFactory.Vehicle;
using QuantumCarFactory.Factory;

namespace QuantumCarFactory.Main
{
    /// <summary>
    /// Entry point — demonstrates every feature of the Quantum Car Factory.
    ///
    /// Scenarios covered:
    ///   1. Gasoline car  — full drive cycle
    ///   2. Electronic car — full drive cycle
    ///   3. Hybrid car    — electric ↔ gasoline switch at 50 km/h boundary
    ///   4. Engine replacement on an existing stopped car
    ///   5. Edge-case guard: trying to stop while still moving
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            CarFactory factory = CarFactory.Instance;

            Separator("1. GASOLINE CAR DEMO");
            TestGasolineCar(factory);

            Separator("2. ELECTRONIC CAR DEMO");
            TestElectronicCar(factory);

            Separator("3. HYBRID CAR DEMO");
            TestHybridCar(factory);

            Separator("4. ENGINE REPLACEMENT DEMO");
            TestEngineReplacement(factory);

            Separator("5. EDGE-CASE: STOP WHILE MOVING");
            TestStopWhileMoving(factory);
        }

        // ── Test Scenarios ────────────────────────────────────────────────────

        static void TestGasolineCar(CarFactory factory)
        {
            Car car = factory.CreateCar(EngineType.Gasoline);
            car.Start();
            car.Accelerate();   // 20
            car.Accelerate();   // 40
            car.Accelerate();   // 60
            car.Brake();        // 40
            car.Brake();        // 20
            car.Brake();        // 0
            car.Stop();
        }

        static void TestElectronicCar(CarFactory factory)
        {
            Car car = factory.CreateCar(EngineType.Electronic);
            car.Start();
            car.Accelerate();   // 20
            car.Accelerate();   // 40
            car.Brake();        // 20
            car.Brake();        // 0
            car.Stop();
        }

        static void TestHybridCar(CarFactory factory)
        {
            Car car = factory.CreateCar(EngineType.Hybrid);
            car.Start();
            car.Accelerate();   // 20  → Electric
            car.Accelerate();   // 40  → Electric
            car.Accelerate();   // 60  → switches to Gasoline
            car.Accelerate();   // 80  → Gasoline
            car.Accelerate();   // 100 → Gasoline
            car.Brake();        // 80  → Gasoline
            car.Brake();        // 60  → Gasoline
            car.Brake();        // 40  → switches back to Electric
            car.Brake();        // 20  → Electric
            car.Brake();        // 0   → Electric
            car.Stop();
        }

        static void TestEngineReplacement(CarFactory factory)
        {
            Car car = factory.CreateCar(EngineType.Gasoline);
            car.Start();
            car.Accelerate();   // 20
            car.Brake();        // 0
            car.Stop();

            // Swap engine while the car is stopped
            factory.ReplaceEngine(car, EngineType.Hybrid);

            car.Start();
            car.Accelerate();   // 20 → Electric
            car.Accelerate();   // 40 → Electric
            car.Accelerate();   // 60 → Gasoline
            car.Brake();        // 40 → Electric
            car.Brake();        // 20 → Electric
            car.Brake();        // 0
            car.Stop();
        }

        static void TestStopWhileMoving(CarFactory factory)
        {
            Car car = factory.CreateCar(EngineType.Gasoline);
            car.Start();
            car.Accelerate();   // 20
            car.Stop();         // ← should warn: must brake to 0 first
            car.Brake();        // 0
            car.Stop();         // ← now succeeds
        }

        // ── Helper ────────────────────────────────────────────────────────────

        static void Separator(string title)
        {
            Console.WriteLine();
            Console.WriteLine(new string('=', 60));
            Console.WriteLine($"  {title}");
            Console.WriteLine(new string('=', 60));
        }
    }
}
