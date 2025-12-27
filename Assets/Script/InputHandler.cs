using UnityEngine;
using UnityEngine.InputSystem;

public abstract class InputHandler : MonoBehaviour
{
    protected InputSystem_Actions input;

    protected virtual void Awake()
    {
        input = new InputSystem_Actions();
    }

    protected virtual void OnEnable()
    {
        input.Enable();
    }

    protected virtual void OnDisable()
    {
        input.Disable();
    }
}
