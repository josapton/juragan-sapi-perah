using Godot;

/// <summary>
/// Menangani semua input pemain.
/// Mirip dengan GameInput.cs di Kitchen Chaos (Unity).
/// Signal = pengganti C# Events di Unity.
/// </summary>
public partial class GameInput : Node
{
    // Signal = mirip event Action di Unity
    [Signal] public delegate void OnInteractActionEventHandler();
    [Signal] public delegate void OnInteractAlternateActionEventHandler();
    [Signal] public delegate void OnPauseActionEventHandler();

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("interact"))
        {
            EmitSignal(SignalName.OnInteractAction);
        }

        if (@event.IsActionPressed("interact_alt"))
        {
            EmitSignal(SignalName.OnInteractAlternateAction);
        }

        if (@event.IsActionPressed("pause"))
        {
            EmitSignal(SignalName.OnPauseAction);
        }
    }

    /// <summary>
    /// Mendapatkan vektor movement yang sudah dinormalisasi.
    /// Mirip dengan GetMovementVectorNormalized() di Kitchen Chaos.
    /// </summary>
    public Vector2 GetMovementVectorNormalized()
    {
        Vector2 inputVector = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        return inputVector.Normalized();
    }
}
