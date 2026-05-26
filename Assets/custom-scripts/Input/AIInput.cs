using UnityEngine;

public class AIInput : MonoBehaviour, ICarInput
{
    private float horizontal;
    private float vertical;

    public void SetActions(float h, float v)
    {
        horizontal = h;
        vertical = v;
    }

    public float GetHorizontal()
    {
        return horizontal;
    }

    public float GetVertical()
    {
        return vertical;
    }
}
