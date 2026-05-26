using System.Collections;

public interface IPowerUpEffect
{
    bool IsActive { get; }
    IEnumerator Apply(IVehicle vehicle, float duration);
    void ForceStop(IVehicle vehicle);
}
