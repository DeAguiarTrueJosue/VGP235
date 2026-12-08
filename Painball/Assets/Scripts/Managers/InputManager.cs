using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [SerializeField] InputActionAsset inputActions;

    public static ButtonInput touch = new();
    public static Vector2Input touchPosition = new();
    public static Vector2Input deltaTouchPosition = new();
    private void Start()
    {
        touch.Initialize(inputActions, "Click");
        touchPosition.Initialize(inputActions, "MousePosition");
        deltaTouchPosition.Initialize(inputActions, "DeltaMousePosition");
    }
    private void Update()
    {
        touch.Update();
        touchPosition.Update();
        deltaTouchPosition.Update();
    }
}

[Serializable]
public abstract class CustomInput
{
    public string name;
    [SerializeField] protected InputAction action;
    public void Initialize(InputActionAsset actions, string name)
    {
        this.name = name;
        action = actions.FindAction(name);
    }
    public abstract void Update();
}

[Serializable]
public class ButtonInput : CustomInput
{
    public bool pressed = false;
    public float lastPressed = float.MinValue;
    public bool released = false;
    public float lastReleased = float.MinValue;
    public bool held = false;
    public override void Update()
    {
        pressed = action.WasPressedThisFrame();
        if (pressed) { lastPressed = Time.time; }
        released = action.WasReleasedThisFrame();
        if (released) { lastReleased = Time.time; }
        held = action.IsPressed();
    }
}

[Serializable]
public class Vector2Input : CustomInput
{
    public Vector2 value = Vector2.zero;
    public float lastValueChange = float.MinValue;
    public override void Update()
    {
        Vector2 newValue = action.ReadValue<Vector2>();
        if (newValue != value) { lastValueChange = Time.time; }
        value = newValue;
    }
}