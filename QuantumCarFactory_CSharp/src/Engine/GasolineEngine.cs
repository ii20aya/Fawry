namespace QuantumCarFactory.Engine
{
    /// <summary>
    /// A petrol-powered engine.
    /// All behaviour is inherited from <see cref="AbstractEngine"/>.
    /// </summary>
    public class GasolineEngine : AbstractEngine
    {
        public override string EngineName => "GasolineEngine";
    }
}
