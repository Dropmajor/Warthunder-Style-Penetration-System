using Godot;
using System.Collections.Generic;
using System.Linq;
using static PenetrationSystem;

public partial class ReplaySystem : Node3D
{
    public static ReplaySystem instance;

    [Export]
    PackedScene shellPrefab;
    [Export]
    PackedScene APCRPrefab;
    [Export]
    PackedScene shrapnelPrefab;
    List<ReplayInstance> activeReplays = new List<ReplayInstance>();
    [Export]
    MeshInstance3D interiorStencil;

    public override void _Ready()
    {
        instance = this;
        interiorStencil.Visible = false;
    }

    [Export]
    float distanceSpeed = 0.35f;

    public void ReplayPenetration(HitHistory[] hitHistory, DamageModel targetedModel, Vector3 origin, 
        ShellType shellType, float caliber)
    {
        MeshInstance3D shell = CreateProjectile(shellType, caliber);
        ReplayInstance replay = new ReplayInstance(shell);
        activeReplays.Add(replay);
        Vector3 lastDistancePoint = origin;
        float[] distances = new float[hitHistory.Length];

        for (int i = 0; i < hitHistory.Length; i++)
        {
            distances[i] = hitHistory[i].hitPoint.DistanceTo(lastDistancePoint);
            lastDistancePoint = hitHistory[i].hitPoint;
        }

        Vector3 lastHitPoint = origin;
        Tween tween = GetTree().CreateTween();
        
        shell.GlobalPosition = origin;
        if (shellType == ShellType.Spalling)
        {
            shell.Scale = new Vector3(0.1f, 0.1f, 0.1f);
            shell.SetLayerMaskValue(2, true);
        }

        for (int i = 0; i < hitHistory.Length; i++)
        {
            float stageDuration = distances[i] * distanceSpeed;
            Vector3 hitPoint = hitHistory[i].hitPoint;

            Callable stencilShow = Callable.From(() => InitialiseStencil(hitPoint));

            if(hitPoint != shell.GlobalPosition)
            {
                Callable lookAt = Callable.From(() => shell.LookAt(hitPoint, Vector3.Up));
                tween.TweenCallback(lookAt);
            }
            tween.TweenProperty(shell, "global_position", hitPoint, stageDuration);
            tween.TweenCallback(stencilShow);
            shell.SetLayerMaskValue(2, true);

            foreach (HitHistory[] spall in hitHistory[i].Spalling)
            {
                Callable spallReplay = Callable.From(() => ReplayPenetration(spall, targetedModel, hitPoint, ShellType.Spalling, 10));
                tween.TweenCallback(spallReplay);
            }
            lastHitPoint = hitPoint;

            if (hitHistory[i].HitComponent is DamageComponent component)
            {
                if (component is DamageableComponent damagedComponent)
                {
                    int componentHealth = ((int)hitHistory[i].newHealth);
                    Callable display = Callable.From(() => damagedComponent.UpdateColour(componentHealth));
                    tween.TweenCallback(display);
                }
                else if(component is ArmourPlate hitPlate && shellType != ShellType.Spalling)
                {
                    Callable display = Callable.From(() => hitPlate.DisplayImpact());
                    tween.TweenCallback(display);
                }
            }
        }
        Callable end = Callable.From(() => EndReplay(replay));
        tween.TweenCallback(end);
    }

    MeshInstance3D CreateProjectile(ShellType type, float caliber)
    {
        MeshInstance3D shell;
        switch (type)
        {
            case ShellType.Spalling:
                shell = (MeshInstance3D)shrapnelPrefab.Instantiate();
                break;
            case ShellType.APCR:
                shell = (MeshInstance3D)APCRPrefab.Instantiate();
                break;
            default:
                shell = (MeshInstance3D)shellPrefab.Instantiate();
                break;
        }
        if(type != ShellType.Spalling)
        {
            float meshDefaultDiameter = shell.GetAabb().Size.X * shell.Scale.X;
            float scaleValue = caliber / meshDefaultDiameter;
            shell.Scale = new Vector3(scaleValue, scaleValue, scaleValue);
        }
        GetTree().Root.AddChild(shell);
        return shell;
    }

    void InitialiseStencil(Vector3 hitPoint)
    {
        if (!interiorStencil.Visible)
        {
            interiorStencil.GlobalPosition = hitPoint;
            interiorStencil.Scale = new Vector3(0.05f, 0.05f, 0.05f);
            interiorStencil.Visible = true;
            Tween stencilTween = GetTree().CreateTween();
            stencilTween.TweenProperty(interiorStencil, "scale", new Vector3(16, 16, 16), 1.3f);
        }
    }

    void EndReplay(ReplayInstance instance)
    {
        instance.shellInstance.QueueFree();
        activeReplays.Remove(instance);

        if(activeReplays.Count == 0)
        {
            Tween stencilTween = GetTree().CreateTween();
            stencilTween.TweenInterval(0.4f);
            stencilTween.TweenProperty(interiorStencil, "scale", new Vector3(0.05f, 0.05f, 0.05f), 0.7f);
            stencilTween.TweenProperty(interiorStencil, "visible", false, 0);
        }
    }

    struct ReplayInstance(Node3D _shellInstance) {
        public Node3D shellInstance = _shellInstance;
    }
}
