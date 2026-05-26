using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IPowerUpEffect
{
    PowerUpType Type { get; }
    /// <summary>
    /// Tags describing currently active states (e.g. "Spinning", "Reversed").
    /// Used by PowerUpEffectManager for state queries without concrete type coupling.
    /// </summary>
    IEnumerable<string> ActiveTags { get; }
    IEnumerator Execute(GameObject target, float duration, IVehicleController vehicle);
}
