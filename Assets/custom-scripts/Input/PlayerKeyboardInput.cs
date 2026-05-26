using UnityEngine;

public class PlayerKeyboardInput : MonoBehaviour, ICarInput
{
    public float GetHorizontal()
    {
        return Input.GetAxis("Horizontal");
    }

    public float GetVertical()
    {
        return -Input.GetAxis("Vertical");
    }
}
