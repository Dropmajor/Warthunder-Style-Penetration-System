using Godot;
using Godot.Collections;
using System;
using static PenetrationSystem;

public partial class Camera : Node3D
{
    public static Camera instance;
    public static float velocity = 830;
    public static float mass = 2.06f;
    public static int caliber = 50;
    public static int distance = 0;
    public static int heFiller = 10;
    public static float coreMass = 1.1f;
    public static ShellType type = ShellType.AP;

    [Export]
    Camera3D camera;
    [Export]
    Camera3D componentCamera;
    [Export]
    SubViewport componentCameraViewport;
    bool rightClickHeld = false;
    [Export]
    float sensitivity = 5f;
    [Export]
    Node3D cameraPoint;

    [Export]
    RichTextLabel thicknessDisplay;
    [Export]
    RichTextLabel effectiveThicknessDisplay;
    [Export]
    RichTextLabel angleDisplay;

    Vector3 origin = Vector3.Zero;
    Vector3 end = Vector3.Zero;

    public override void _Ready()
    {
        Vector2 screenSize = GetViewport().GetVisibleRect().Size;
        componentCameraViewport.Size = (Vector2I)screenSize;
    }

    public override void _Process(double delta)
    {
        if(Input.IsMouseButtonPressed(MouseButton.Right))
            rightClickHeld = true;
        else
            rightClickHeld = false;

        if (Input.IsActionJustPressed("left_click"))
            RunPenetrationSim();

        //DebugDraw3D.DrawLine(origin, end);
        //if (lastResult.Length != 0)
        //    DrawPenetration(lastResult, origin, Colors.Red);

        Vector3 rayOrigin = camera.ProjectRayOrigin(GetViewport().GetMousePosition());
        Vector3 rayDir = camera.ProjectRayNormal(GetViewport().GetMousePosition());
        Vector3 rayEnd = rayOrigin + rayDir * 100f;
        PhysicsRayQueryParameters3D query = PhysicsRayQueryParameters3D.Create(rayOrigin, rayEnd);
        Dictionary result = GetWorld3D().DirectSpaceState.IntersectRay(query);
        if (result.Count != 0)
        {
            Node3D foundObject = ((Node3D)result["collider"]).GetParentNode3D();
            if (foundObject is DamageModel model)
            {
                IntersectResult[] hitResult = PenetrationSystem.GetPathOfTravelCollisions(rayOrigin, rayDir, model);
                if (hitResult.Length > 0)
                {
                    thicknessDisplay.Text = hitResult[0].component.thickness.ToString() + "mm";
                    float effectiveThickness = hitResult[0].component.thickness / Mathf.Cos(hitResult[0].angle);
                    effectiveThicknessDisplay.Text = effectiveThickness.ToString() + "mm";
                    angleDisplay.Text = (Mathf.Round(Mathf.RadToDeg(hitResult[0].angle) * 10) / 10f) + "°";
                }
            }
        }
    }

    void DrawPenetration(HitHistory[] penetrationHistory, Vector3 origin, Color colour)
    {
        Vector3 cubeSize = new Vector3(0.2f, 0.2f, 0.2f);
        Vector3 lastPoint = origin;
        for (int i = 0; i < penetrationHistory.Length; i++)
        {
            DebugDraw3D.DrawBox(penetrationHistory[i].hitPoint - cubeSize / 3, Quaternion.Identity, cubeSize, colour);
            DebugDraw3D.DrawLine(penetrationHistory[i].hitPoint, lastPoint, colour);
            lastPoint = penetrationHistory[i].hitPoint;
            if (penetrationHistory[i].Spalling.Length != 0)
            {
                for (int j = 0; j < penetrationHistory[i].Spalling.Length; j++)
                {
                    DrawPenetration(penetrationHistory[i].Spalling[j], penetrationHistory[i].hitPoint, Colors.Green);
                }
            }
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouseMovement && rightClickHeld)
        {
            float rotationX = mouseMovement.Relative.Y;
            float rotationY = -mouseMovement.Relative.X;
            rotationY *= sensitivity* (float)GetProcessDeltaTime();
            rotationX *= sensitivity * (float)GetProcessDeltaTime();

            RotateObjectLocal(Vector3.Right, -rotationX);
            RotateY(rotationY);

            camera.GlobalPosition = cameraPoint.GlobalPosition;
            camera.GlobalRotation = cameraPoint.GlobalRotation;
            componentCamera.GlobalPosition = cameraPoint.GlobalPosition;
            componentCamera.GlobalRotation = cameraPoint.GlobalRotation;
        }
    }

    void RunPenetrationSim()
    {
        Vector3 rayOrigin = camera.ProjectRayOrigin(GetViewport().GetMousePosition());
        Vector3 rayDir = camera.ProjectRayNormal(GetViewport().GetMousePosition());
        Vector3 rayEnd = rayOrigin + rayDir * 100f;
        PhysicsRayQueryParameters3D query = PhysicsRayQueryParameters3D.Create(rayOrigin, rayEnd);
        Dictionary result = GetWorld3D().DirectSpaceState.IntersectRay(query);
        if (result.Count != 0)
        {
            Node3D foundObject = ((Node3D)result["collider"]).GetParentNode3D();
            if(foundObject is DamageModel model)
            {
                Shell shell = CreateShell();
                shell.velocity = PenetrationSystem.CalculateVelocityAtDistance(shell, distance);
                HitHistory[] lastResult = 
                    PenetrationSystem.RunPenetrationSimulation((Vector3)result["position"], rayDir, model, shell);

                origin = rayOrigin;
                end = (Vector3)result["position"];
                
                ReplaySystem.instance.ReplayPenetration(lastResult, model, origin, type, shell.caliber);
            }
        }
    }

    public static Shell CreateShell()
    {
        Shell shell;
        switch (type)
        {
            case ShellType.APHE:
                shell = new APHE(ShellType.AP, velocity, caliber, mass, heFiller, 1, 10);
                break;
            case ShellType.APCR:
                shell = new APCR(ShellType.AP, velocity, caliber, mass, coreMass);
                break;
            default:
                shell = new(ShellType.AP, velocity, caliber, mass);
                break;
        }
        return shell;
    }
}
