using Godot;

public partial class Player : CharacterBody3D {
    [ExportGroup("Movement")]
    [Export] private float _speed = 8;
    [Export] private float _jumpVelocity = 4;
    [Export] private float _turnSpeed = 8;

    [ExportGroup("Camera")]
    [Export] private float _mouseSensitivity = 0.25f;
    [Export] private float _lookDownPitchLimit = 60;
    [Export] private float _lookUpPitchLimit = 70;
    [Export] private float _cameraSmoothingRate = 20;

    [ExportGroup("Node References")]
    [Export] private Node3D _cameraPivot;
    [Export] private SpringArm3D _cameraSpringArm;
    [Export] private Node3D _modelPivot;

    private float _targetYaw;
    private float _targetPitch;

    public override void _Ready() {
        Input.MouseMode = Input.MouseModeEnum.Captured;
        _cameraSpringArm.AddExcludedObject(GetRid());
    }

    public override void _UnhandledInput(InputEvent @event) {
        if (@event is InputEventMouseMotion mouseMotion && Input.MouseMode == Input.MouseModeEnum.Captured) {
            _targetPitch -= mouseMotion.Relative.Y * _mouseSensitivity;
            _targetYaw -= mouseMotion.Relative.X * _mouseSensitivity;

            _targetPitch = Mathf.Clamp(
                _targetPitch,
                -_lookDownPitchLimit,
                _lookUpPitchLimit
            );
        }

        if (@event is InputEventMouseButton { Pressed: true } && Input.MouseMode == Input.MouseModeEnum.Visible) {
            Input.MouseMode = Input.MouseModeEnum.Captured;
            GetViewport().SetInputAsHandled();
        }

        if (@event.IsActionPressed("cancel")) {
            Input.MouseMode = Input.MouseModeEnum.Visible;
        }
    }

    private void RotateCameraTowardMouse(float delta) {
        Quaternion currentRotation = _cameraPivot.Basis.GetRotationQuaternion();
        Quaternion yawRotation = new Quaternion(Vector3.Up, Mathf.DegToRad(_targetYaw));
        Quaternion pitchRotation = new Quaternion(Vector3.Right, Mathf.DegToRad(_targetPitch));
        float weight = 1f - Mathf.Exp(-_cameraSmoothingRate * (float)delta);
        Quaternion smoothedRotation = currentRotation.Slerp(yawRotation * pitchRotation, weight);

        _cameraPivot.Basis = new Basis(smoothedRotation);
    }

    private void RotateModelTowardDirection(Vector3 direction, float delta) {
        if (direction == Vector3.Zero)
            return;

        float currentYaw = _modelPivot.Rotation.Y;
        float targetYaw = Mathf.Atan2(-direction.X, -direction.Z);
        float newYaw = Mathf.RotateToward(
            currentYaw,
            targetYaw,
            _turnSpeed * delta
        );

        _modelPivot.Rotation = new Vector3(0, newYaw, 0);
    }

    public override void _PhysicsProcess(double delta) {
        Vector2 input = Input.GetVector("left", "right", "forward", "backward");

        float yaw = _cameraPivot.Rotation.Y;
        Vector3 direction = new Vector3(input.X, 0, input.Y).Rotated(Vector3.Up, yaw);

        Vector3 velocity = Velocity;
        velocity.X = direction.X * _speed;
        velocity.Z = direction.Z * _speed;

        if (!IsOnFloor()) { // Fall
            velocity += GetGravity() * (float)delta;
        } else if (Input.IsActionJustPressed("jump")) { // Jump
            velocity.Y = _jumpVelocity;
        }

        Velocity = velocity;

        RotateCameraTowardMouse((float)delta);
        RotateModelTowardDirection(direction, (float)delta);
        MoveAndSlide();
    }
}
