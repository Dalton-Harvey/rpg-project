using Godot;

public partial class Player : CharacterBody3D
{
	public const float Speed = 5.0f;
	public const float JumpVelocity = 4.5f;
    public const float Sensitivity = 0.1f;
    public float TwistInput = 0.0f;
    public float PitchInput = 0.0f;
    public Node3D Head;

    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Captured;
        Head = GetNode<Node3D>("Head");
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("ui_cancel"))
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
        }

        if (@event is InputEventMouseButton {Pressed: true} && Input.MouseMode == Input.MouseModeEnum.Visible)
        {
            Input.MouseMode = Input.MouseModeEnum.Captured;
            GetViewport().SetInputAsHandled();
        }

        if (@event is InputEventMouseMotion mouseMotion)
        {
            TwistInput -= mouseMotion.ScreenRelative.X * Sensitivity;
            PitchInput -= mouseMotion.ScreenRelative.Y * Sensitivity;
            PitchInput = Mathf.Clamp(PitchInput, -85, 85);
        }
    }

    public override void _Process(double delta)
    {
        Quaternion current_q = Head.Basis.GetRotationQuaternion();
        Quaternion twist_q = new Quaternion(Vector3.Up, Mathf.DegToRad(TwistInput));
        Quaternion pitch_q = new Quaternion(Vector3.Right, Mathf.DegToRad(PitchInput));
        Quaternion smoothed_q = current_q.Slerp(twist_q * pitch_q, (float)(delta * 20.0));
        Head.Basis = new Basis(smoothed_q);
    }

	public override void _PhysicsProcess(double delta)
	{
		Vector3 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 inputDir = Input.GetVector("left", "right", "forward", "backward");
		Vector3 direction = (Head.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Z = direction.Z * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}
}
