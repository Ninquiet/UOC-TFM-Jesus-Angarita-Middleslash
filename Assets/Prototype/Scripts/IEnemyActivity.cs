namespace Aberracion
{
    public interface IEnemyActivity
    {
        bool IsAirborne { get; }
        void SetSimulationEnabled(bool enabled);
    }
}
