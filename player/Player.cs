using Godot;
using System;

public partial class Player : CharacterBody3D
{
    //Player Movement Vars
	[Export]
	public int Speed { get; set; } = 5;

	[Export]
	public int FallAcceleration { get; set; } = 75;

	private Vector3 _targetVelocity = Vector3.Zero;

    //Player Camera Vars
    [Export]
    public float MouseSensitivy = 0.5f;
    
    private float TwistInput = 0.0f;
    private float PitchInput = 0.0f;

    private Node3D _cameraPivot;

    public override void _Ready()
    {
        _cameraPivot = GetNode<Node3D>("CameraPivot");

        Input.MouseMode = Input.MouseModeEnum.Captured;

        var springArm = GetNode<SpringArm3D>("CameraPivot/SpringArm3D");

        springArm.AddExcludedObject(GetRid());
    }
    
    public override void _UnhandledInput(InputEvent @event)
    {
        if(@event is InputEventMouseMotion mouseMotion && Input.MouseMode == Input.MouseModeEnum.Captured)
        {
            Vector3 rotation = _cameraPivot.Rotation;

            PitchInput -= mouseMotion.Relative.Y * MouseSensitivy;
            TwistInput -= mouseMotion.Relative.X * MouseSensitivy;
            
            PitchInput = Mathf.Clamp(
                PitchInput,
                -80,
                80
            );

        }

        if(@event.IsActionPressed("ui_cancel"))
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
        }
    }

    public override void _Process(double delta)
    {
        Quaternion current_q = _cameraPivot.Basis.GetRotationQuaternion();
        Quaternion twist_q = new Quaternion(Vector3.Up, Mathf.DegToRad(TwistInput));
        Quaternion pitch_q = new Quaternion(Vector3.Right, Mathf.DegToRad(PitchInput));
        Quaternion smoothed_q = current_q.Slerp(twist_q * pitch_q, (float)(delta * 20.0));
        _cameraPivot.Basis = new Basis(smoothed_q);
    }

	public override void _PhysicsProcess(double delta)
	{
		var direction = Vector3.Zero;

		if(Input.IsActionPressed("move_right"))
		{
			direction.X += 1.0f;
		}

		if(Input.IsActionPressed("move_left"))
		{
			direction.X -= 1.0f;
		}

		if(Input.IsActionPressed("move_back"))
		{
			direction.Z += 1.0f;
		}

		if(Input.IsActionPressed("move_forward"))
		{
			direction.Z -= 1.0f;
		}

		if(direction != Vector3.Zero)
		{
			direction = direction.Normalized();

			GetNode<Node3D>("Pivot").Basis = Basis.LookingAt(direction);
		}


		_targetVelocity.X = direction.X * Speed;
		_targetVelocity.Z = direction.Z * Speed;

		if(!IsOnFloor())
		{
			_targetVelocity.Y -= FallAcceleration * (float)delta;
		}

		Velocity = _targetVelocity;
		MoveAndSlide();
	}

}
