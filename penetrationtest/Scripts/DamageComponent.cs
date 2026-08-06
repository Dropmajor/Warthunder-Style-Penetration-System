using Godot;
using System;
using System.ComponentModel;

public partial class DamageComponent : MeshInstance3D
{
    [Export]
    public int thickness = 0;
    [Export]
    public bool allowMultihit = true;
    [Export]
    bool DebugPoints = false;

    public override void _Ready()
    {
        this.Layers = 2;
    }

    public override void _Process(double delta)
    {
        if (DebugPoints)
        {
            Vector3[] componentFaces = Mesh.GetFaces();
            for (int i = 0; i < componentFaces.Length; i += 3)
            {
                Vector3 vertex1 = GlobalPosition + ApplyRotation(componentFaces[i], GlobalRotation);
                Vector3 vertex2 = GlobalPosition + ApplyRotation(componentFaces[i + 1], GlobalRotation);
                Vector3 vertex3 = GlobalPosition + ApplyRotation(componentFaces[i + 2], GlobalRotation);
                DebugDraw3D.DrawBox(vertex1, Quaternion.Identity, new Vector3(0.1f, 0.1f, 0.1f), Colors.Green);
                DebugDraw3D.DrawBox(vertex2, Quaternion.Identity, new Vector3(0.1f, 0.1f, 0.1f), Colors.Green);
                DebugDraw3D.DrawBox(vertex3, Quaternion.Identity, new Vector3(0.1f, 0.1f, 0.1f), Colors.Green);
            }
        }
    }

    public static Vector3 ApplyRotation(Vector3 point, Vector3 rotation)
    {
        Basis basis = Basis.FromEuler(rotation);
        return basis * point;
    }
}
